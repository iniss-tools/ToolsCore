using System.Collections;

namespace ToolsCore.Iniss2.Grafikon;

/// <summary>
/// Grafikon jednej stanice: zastavenia vlakov z GV.XML a ich kolaje.
/// </summary>
public sealed class StationTimetable
{
    private readonly Dictionary<string, (DateOnly From, DateOnly To)> _ranges;
    private readonly Dictionary<TrainPosition, BitArray> _positionDays = [];

    private StationTimetable(DirListGroup group, DirListItem station, GvFile gv, IReadOnlyList<TrackDefinition> tracks, IReadOnlyList<TrainPosition> positions)
    {
        Group = group;
        Station = station;
        Tracks = tracks;
        Trains = gv.Trains;
        Positions = positions;
        _ranges = gv.TrainRanges(station.Station);
        Calls = gv.Trains
            .SelectMany(train => train.Variants.SelectMany(variant => variant.Stops
                .Select((stop, index) => (stop, index))
                .Where(item => item.stop.Station == station.Station && item.stop.IsInterest)
                .Select(item => new StationCall(train, variant, item.index))))
            .ToList();
    }

    /// <summary>
    /// Grafikon, do ktoreho stanica patri.
    /// </summary>
    public DirListGroup Group { get; }

    /// <summary>
    /// Stanica.
    /// </summary>
    public DirListItem Station { get; }

    /// <summary>
    /// Zastavenia vlakov v stanici v poradi suboru GV.XML.
    /// </summary>
    public IReadOnlyList<StationCall> Calls { get; }

    /// <summary>
    /// Kolaje stanice.
    /// </summary>
    public IReadOnlyList<TrackDefinition> Tracks { get; }

    /// <summary>
    /// Kolaje vlakov (Positions.xml) v poradi suboru.
    /// </summary>
    public IReadOnlyList<TrainPosition> Positions { get; }

    /// <summary>
    /// Vlaky grafikonu tak, ako ich drzi server, v poradi suboru GV.XML. Stanice nacitane cez
    /// <see cref="ReadMany(string, DirListGroup, IReadOnlyList{DirListItem})" /> maju spolocny zoznam.
    /// </summary>
    public IReadOnlyList<GvTrain> Trains { get; }

    /// <summary>
    /// Nacita grafikon stanice.
    /// </summary>
    /// <param name="dataDir">priecinok dat servera</param>
    /// <param name="group">grafikon</param>
    /// <param name="station">stanica grafikonu</param>
    public static StationTimetable Read(string dataDir, DirListGroup group, DirListItem station)
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(station);

        return Read(dataDir, group, station, GvFile.Load(Path.Combine(dataDir, group.Name)));
    }

    /// <summary>
    /// Grafikon stanice z vlakov v pamati (napr. s neulozenymi zmenami): pohlad servera sa z nich zostavi rovnako ako pri
    /// nacitani suboru, kolaje a MOS.xml su zo suborov stanic.
    /// </summary>
    /// <param name="dataDir">priecinok dat servera</param>
    /// <param name="group">grafikon</param>
    /// <param name="station">stanica grafikonu</param>
    /// <param name="timetable">vlaky grafikonu tak, ako su v subore (<see cref="GvFile.Load" />)</param>
    public static StationTimetable Read(string dataDir, DirListGroup group, DirListItem station, GvFile timetable)
    {
        ArgumentNullException.ThrowIfNull(station);

        return ReadMany(dataDir, group, [station], timetable)[0];
    }

    /// <summary>
    /// Nacita grafikony viacerych stanic nad jednym pohladom servera: zastavenia toho isteho vlaku maju vo vsetkych
    /// staniciach rovnaky <see cref="GvTrain" /> aj <see cref="GvVariant" />, takze sa podla nich da vlak sledovat po trase.
    /// </summary>
    /// <param name="dataDir">priecinok dat servera</param>
    /// <param name="group">grafikon</param>
    /// <param name="stations">stanice grafikonu</param>
    /// <returns>grafikony stanic v poradi <paramref name="stations" /></returns>
    public static IReadOnlyList<StationTimetable> ReadMany(string dataDir, DirListGroup group, IReadOnlyList<DirListItem> stations)
    {
        ArgumentNullException.ThrowIfNull(group);

        return ReadMany(dataDir, group, stations, GvFile.Load(Path.Combine(dataDir, group.Name)));
    }

    /// <summary>
    /// Grafikony viacerych stanic z vlakov v pamati - pozri <see cref="ReadMany(string, DirListGroup, IReadOnlyList{DirListItem})" />.
    /// </summary>
    /// <param name="dataDir">priecinok dat servera</param>
    /// <param name="group">grafikon</param>
    /// <param name="stations">stanice grafikonu</param>
    /// <param name="timetable">vlaky grafikonu tak, ako su v subore (<see cref="GvFile.Load" />)</param>
    /// <returns>grafikony stanic v poradi <paramref name="stations" /></returns>
    public static IReadOnlyList<StationTimetable> ReadMany(string dataDir, DirListGroup group, IReadOnlyList<DirListItem> stations, GvFile timetable)
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(stations);
        ArgumentNullException.ThrowIfNull(timetable);

        var groupDir = Path.Combine(dataDir, group.Name);
        string StationDir(DirListItem item) => Path.Combine(groupDir, item.Directory);

        // PositionsDef.xml server v kazdej stanici nevyzaduje
        return Create(group, stations, timetable, item => MosFile.Read(StationDir(item)),
            item => File.Exists(Path.Combine(StationDir(item), PositionsDefFile.FileName)) ? PositionsDefFile.Read(StationDir(item)) : [],
            item => PositionsFile.Read(StationDir(item)));
    }

    /// <summary>
    /// Grafikony viacerych stanic z dat v pamati (napr. s neulozenymi zmenami kolaji alebo MOS.xml) - pozri
    /// <see cref="ReadMany(string, DirListGroup, IReadOnlyList{DirListItem})" />.
    /// </summary>
    /// <param name="group">grafikon</param>
    /// <param name="stations">stanice grafikonu</param>
    /// <param name="timetable">vlaky grafikonu tak, ako su v subore (<see cref="GvFile.Load" />)</param>
    /// <param name="mos">zaznamy MOS.xml stanice grafikonu (vola sa pre kazdu stanicu grafikonu)</param>
    /// <param name="tracks">kolaje stanice (PositionsDef.xml)</param>
    /// <param name="positions">kolaje vlakov v stanici (Positions.xml)</param>
    /// <returns>grafikony stanic v poradi <paramref name="stations" /></returns>
    public static IReadOnlyList<StationTimetable> Create(DirListGroup group, IReadOnlyList<DirListItem> stations, GvFile timetable,
        Func<DirListItem, IReadOnlyList<MosTrain>> mos, Func<DirListItem, IReadOnlyList<TrackDefinition>> tracks,
        Func<DirListItem, IReadOnlyList<TrainPosition>> positions)
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(stations);
        ArgumentNullException.ThrowIfNull(timetable);
        ArgumentNullException.ThrowIfNull(mos);
        ArgumentNullException.ThrowIfNull(tracks);
        ArgumentNullException.ThrowIfNull(positions);

        var records = new Dictionary<int, List<MosTrain>>();
        foreach (var item in group.Items.Where(item => !records.ContainsKey(item.Station)))
            records[item.Station] = [.. mos(item)];
        var server = timetable.ForServer(group.Items.Select(item => item.Station).ToHashSet(), records);

        return stations.Select(station => new StationTimetable(group, station ?? throw new ArgumentException(null, nameof(stations)), server,
            tracks(station), positions(station))).ToList();
    }

    /// <summary>
    /// Najde kolaj vlaku v dany den ako server: prvy zaznam s cislom vlaku, ktory v ten den plati. Poznamka zaznamu sa
    /// rozvinie do obdobia, ked vlak s tym cislom stanicou ide.
    /// </summary>
    /// <param name="call">zastavenie vlaku</param>
    /// <param name="run">den jazdy vlaku</param>
    /// <returns>zaznam alebo <see langword="null" />, ak vlak v ten den kolaj nema.</returns>
    public TrainPosition? PositionFor(StationCall call, DateOnly run)
    {
        ArgumentNullException.ThrowIfNull(call);

        var number = call.DepartureNumber;
        if (!_ranges.TryGetValue(number, out var range))
            return null;

        var day = call.DateAtStation(run);
        if (day < range.From || day > range.To)
            return null;

        return Positions.FirstOrDefault(position => position.Train == number && DaysOf(position, range)[day.DayNumber - range.From.DayNumber]);
    }

    /// <summary>
    /// Zastavenia vlakov v stanici v dany den ako ich vidi server: v den jazdy plati prva varianta vlaku, ktora v ten den ide.
    /// Zoradene podla casu v stanici.
    /// </summary>
    /// <param name="day">den v stanici</param>
    public List<StationDayCall> On(DateOnly day)
    {
        var active = new Dictionary<(GvTrain, GvVariant), BitArray>();
        var calls = new List<StationDayCall>();

        foreach (var call in Calls)
        {
            var offset = call.DateAtStation(call.Train.From).DayNumber - call.Train.From.DayNumber;
            var run = day.AddDays(-offset);
            if (run < call.Train.From || run > call.Train.To)
                continue;

            if (!active.TryGetValue((call.Train, call.Variant), out var days))
                active[(call.Train, call.Variant)] = days = call.Train.ActiveDaysOf(call.Variant);

            var index = run.DayNumber - call.Train.From.DayNumber;
            if (index < days.Length && days[index])
                calls.Add(new StationDayCall(call, run, PositionFor(call, run)));
        }

        return [.. calls.OrderBy(call => call.Minute)];
    }

    private BitArray DaysOf(TrainPosition position, (DateOnly From, DateOnly To) range)
    {
        if (!_positionDays.TryGetValue(position, out var days))
            _positionDays[position] = days = GvValidity.Days(range.From, range.To, position.Validity);
        return days;
    }
}
