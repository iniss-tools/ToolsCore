"""Panel Problemy (zoznam problemov v hlavnom okne GVDEditora, GVXEditora a RawBankEditora):
ToolsCore/Forms/Problems/ProblemsView.Designer.cs, .resx, .cs.resx. Navrh pri Segoe UI 9 (7x15).

Generator okien formgen.py je v GVXEditor/tools (repozitare su vedla seba ako v INISSTools). Panel vznikol tymto
skriptom; kym sa Designer.cs neupravi rucne, zmeny patria sem a panel sa vygeneruje znova. Stlpce su rovnake vo vsetkych
programoch (Kod, Popis, Riesenie, Umiestnenie podla IProblemRow), program bez rieseni Riesenie skryje (HasSolution).
"""
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, '..', '..', 'GVXEditor', 'tools'))
from formgen import column, control, generate, item

OUT = os.path.join(HERE, '..', 'ToolsCore', 'Forms', 'Problems')
ICONS = 'ToolsCore.Icons.'
EH = 'System.EventHandler'
P = 'System.Drawing.Point'
S = 'System.Drawing.Size'


# filter zavaznosti ako vo VS: prepinac s ikonou a poctom (text nastavuje kod)
def severity(name, tip, icon):
    return item(ICONS + 'IconToolStripButton', name, code=[
        'Checked = true;',
        'CheckOnClick = true;',
        'CheckState = System.Windows.Forms.CheckState.Checked;',
        'DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;',
        f'IconName = "{icon}";',
    ], text=('', ''), tooltip=tip, events=[('CheckedChanged', EH, 'Filter_Changed')])


# akcia nad vybranym problemom - zobrazi ju program (CanNavigate, CanFix)
def action(name, text, tip, icon, handler):
    return item(ICONS + 'IconToolStripButton', name, code=[
        'DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;',
        f'IconName = "{icon}";',
        'Visible = false;',
    ], text=text, tooltip=tip, events=[('Click', EH, handler)])


def separator(name):
    return item('System.Windows.Forms.ToolStripSeparator', name)


tool_strip = control('System.Windows.Forms.ToolStrip', 'tsProblems', items=[
    severity('tsbErrors', ('Zobraziť chyby', 'Zobrazit chyby'), 'status-error'),
    separator('tssProblems1'),
    severity('tsbWarnings', ('Zobraziť upozornenia', 'Zobrazit upozornění'), 'status-warning'),
    separator('tssProblems2'),
    severity('tsbInfos', ('Zobraziť informácie', 'Zobrazit informace'), 'status-info'),
    separator('tssProblems3'),
    action('tsbNavigate', ('Prejsť na miesto', 'Přejít na místo'), ('Prejsť na miesto vybraného problému', 'Přejít na místo vybraného problému'),
           'target', 'tsbNavigate_Click'),
    action('tsbFix', ('Opraviť', 'Opravit'), ('Opraviť vybraný problém', 'Opravit vybraný problém'), 'wrench', 'tsbFix_Click'),
    item('System.Windows.Forms.ToolStripProgressBar', 'tspbProgress', code=['Visible = false;'], res={'Size': ('100, 22', S)}),
    item('System.Windows.Forms.ToolStripLabel', 'tslStatus', text=('', '')),
    item('ToolsCore.Forms.ToolStripSearchBox', 'tstbSearch', code=[
        'Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;',
        'AutoSize = false;',
    ], res={'Size': ('220, 23', S)}, events=[('TextChanged', EH, 'Filter_Changed')]),
], code=['GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;', 'ImageScalingSize = new System.Drawing.Size(16, 16);',
         'Padding = new System.Windows.Forms.Padding(3, 0, 1, 0);'],
    text=('toolStrip1', 'toolStrip1'),
    res={'Location': ('0, 0', P), 'Size': ('900, 25', S), 'TabIndex': ('1', 'int')})

problems = control('System.Windows.Forms.DataGridView', 'dgvProblems', init=True, columns=[
    # hlavicka bez textu - nazov stlpca v ponuke stlpcov (GridColumns) je jeho ToolTipText
    column('cSeverity', ('', ''), None, 32, image=True, tooltip=('Závažnosť', 'Závažnost')),
    # stlpce su rovnake vo vsetkych programoch (nazvy = kluce sirky a poradia v config.xml), program dodava len hodnoty
    column('cCode', ('Kód', 'Kód'), 'Code', 150),
    column('cDescription', ('Popis', 'Popis'), 'Description', 400, fill=True, min_width=150),
    column('cSolution', ('Riešenie', 'Řešení'), 'Solution', 250),
    column('cLocation', ('Umiestnenie', 'Umístění'), 'Location', 220),
], events=[('CellDoubleClick', 'System.Windows.Forms.DataGridViewCellEventHandler', 'dgvProblems_CellDoubleClick'),
           ('CellFormatting', 'System.Windows.Forms.DataGridViewCellFormattingEventHandler', 'dgvProblems_CellFormatting'),
           ('CellMouseDown', 'System.Windows.Forms.DataGridViewCellMouseEventHandler', 'dgvProblems_CellMouseDown'),
           ('KeyDown', 'System.Windows.Forms.KeyEventHandler', 'dgvProblems_KeyDown'),
           ('SelectionChanged', EH, 'dgvProblems_SelectionChanged')], code=[
    'AllowUserToAddRows = false;',
    'AllowUserToDeleteRows = false;',
    'AllowUserToResizeRows = false;',
    'ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;',
    'MultiSelect = false;',
    'ReadOnly = true;',
    'RowHeadersVisible = false;',
    'SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;',
], res={'Dock': ('Fill', 'Dock'), 'Location': ('0, 25', P), 'Size': ('900, 195', S), 'TabIndex': ('0', 'int')})

view = control('System.Windows.Forms.UserControl', 'ProblemsView', children=[problems, tool_strip])

generate(view, 'ToolsCore.Forms.Problems', OUT, 'System.Windows.Forms.UserControl', form_code=[
    'AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);',
    'AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;',
], form_res={'Size': ('900, 220', S)}, form_text=('', ''))
print('ok')
