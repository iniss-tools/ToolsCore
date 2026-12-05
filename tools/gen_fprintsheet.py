"""Okno tlace zoznamu: ToolsCore/Forms/Print/FPrintSheet.Designer.cs, .resx, .cs.resx. Navrh pri Segoe UI 9 (7x15).

Generator okien formgen.py je v GVXEditor/tools (repozitare su vedla seba ako v INISSTools). Okno vzniklo tymto
skriptom; kym sa Designer.cs neupravi rucne, zmeny patria sem a okno sa vygeneruje znova.
"""
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, '..', '..', 'GVXEditor', 'tools'))
from formgen import control, generate, item

OUT = os.path.join(HERE, '..', 'ToolsCore', 'Forms', 'Print')
ICONS = 'ToolsCore.Icons.'
EH = 'System.EventHandler'
P = 'System.Drawing.Point'
S = 'System.Drawing.Size'


def at(x, y, w, h, index, anchor=None, autosize=False):
    res = {'Location': (f'{x}, {y}', P), 'Size': (f'{w}, {h}', S), 'TabIndex': (str(index), 'int')}
    if anchor:
        res['Anchor'] = (anchor, 'Anchor')
    if autosize:
        res['AutoSize'] = ('True', 'bool')
    return res


def label(name, text, x, y, index, anchor=None):
    return control('System.Windows.Forms.Label', name, text=text, res=at(x, y, 60, 15, index, anchor, autosize=True))


COMBO = ['DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;', 'FormattingEnabled = true;']
BL = 'Bottom, Left'

options = [
    label('lTitle', ('Nadpis:', 'Nadpis:'), 9, 12, 0),
    control('ExControls.ExTextBox', 'tbTitle', events=[('TextChanged', EH, 'Option_Changed')], res=at(9, 31, 262, 23, 1, 'Top, Left, Right')),
    label('lLayout', ('Zobraziť:', 'Zobrazit:'), 9, 66, 2),
    control('ExControls.ExComboBox', 'cboLayout', code=COMBO, events=[('SelectedIndexChanged', EH, 'Option_Changed')],
            res=at(9, 85, 262, 23, 3, 'Top, Left, Right')),
    control('ExControls.ExCheckBox', 'cboxDay', text=('', ''), events=[('CheckedChanged', EH, 'cboxDay_CheckedChanged')],
            res=at(9, 120, 80, 19, 4, autosize=True)),
    control('ExControls.ExDateTimePicker', 'dtpDay', code=['Format = System.Windows.Forms.DateTimePickerFormat.Short;'],
            events=[('ValueChanged', EH, 'Option_Changed')], res=at(9, 143, 150, 23, 5)),
    label('lColumns', ('Stĺpce:', 'Sloupce:'), 9, 178, 6),
    control('ExControls.ExCheckedListBox', 'clbColumns', code=['CheckOnClick = true;', 'FormattingEnabled = true;', 'IntegralHeight = false;'],
            events=[('ItemCheck', 'System.Windows.Forms.ItemCheckEventHandler', 'clbColumns_ItemCheck')],
            res=at(9, 197, 222, 311, 7, 'Top, Bottom, Left, Right')),
    control('ExControls.ExButton', 'bUp', events=[('Click', EH, 'bUp_Click')], res=at(237, 197, 34, 27, 8, 'Top, Right')),
    control('ExControls.ExButton', 'bDown', events=[('Click', EH, 'bDown_Click')], res=at(237, 230, 34, 27, 9, 'Top, Right')),
    label('lSort', ('Zoradiť podľa:', 'Seřadit podle:'), 9, 520, 10, BL),
    control('ExControls.ExComboBox', 'cboSort', code=COMBO, events=[('SelectedIndexChanged', EH, 'Option_Changed')],
            res=at(9, 539, 170, 23, 11, BL)),
    control('ExControls.ExCheckBox', 'cboxDescending', text=('Zostupne', 'Sestupně'), events=[('CheckedChanged', EH, 'Option_Changed')],
            res=at(187, 541, 80, 19, 12, BL, autosize=True)),
    label('lOrientation', ('Orientácia strany:', 'Orientace stránky:'), 9, 574, 13, BL),
    control('ExControls.ExRadioButton', 'rbPortrait', text=('Na výšku', 'Na výšku'), code=['Checked = true;', 'TabStop = true;'],
            events=[('CheckedChanged', EH, 'Option_Changed')], res=at(9, 593, 80, 19, 14, BL, autosize=True)),
    control('ExControls.ExRadioButton', 'rbLandscape', text=('Na šírku', 'Na šířku'), events=[('CheckedChanged', EH, 'Option_Changed')],
            res=at(120, 593, 80, 19, 15, BL, autosize=True)),
    label('lFontSize', ('Veľkosť písma:', 'Velikost písma:'), 9, 627, 16, BL),
    control('ExControls.ExNumericUpDown', 'nudFontSize', init=True,
            code=['DecimalPlaces = 1;', 'Increment = new decimal(new int[] { 5, 0, 0, 65536 });',
                  'Maximum = new decimal(new int[] { 14, 0, 0, 0 });', 'Minimum = new decimal(new int[] { 6, 0, 0, 0 });',
                  'Value = new decimal(new int[] { 85, 0, 0, 65536 });'],
            events=[('ValueChanged', EH, 'Option_Changed')], res=at(120, 624, 70, 23, 17, BL)),
]

p_options = control('System.Windows.Forms.Panel', 'pOptions', children=list(reversed(options)),
                    res={'Dock': ('Left', 'Dock'), 'Location': ('0, 0', P), 'Size': ('280, 661', S), 'TabIndex': ('0', 'int')})

tool_strip = control('System.Windows.Forms.ToolStrip', 'tsPreview', items=[
    item(ICONS + 'IconToolStripButton', 'tsbPrev', code=['DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;', 'IconName = "back";'],
         text=('Predchádzajúca strana', 'Předchozí stránka'), events=[('Click', EH, 'tsbPrev_Click')]),
    item('System.Windows.Forms.ToolStripLabel', 'tslPage', text=('', '')),
    item(ICONS + 'IconToolStripButton', 'tsbNext', code=['DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;', 'IconName = "forward";'],
         text=('Nasledujúca strana', 'Následující stránka'), events=[('Click', EH, 'tsbNext_Click')]),
    item('System.Windows.Forms.ToolStripSeparator', 'tssPreview1'),
    item('System.Windows.Forms.ToolStripLabel', 'tslZoom', text=('Lupa:', 'Lupa:')),
    item('ExControls.ExToolStripComboBox', 'tscbZoom', code=['DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;'],
         events=[('SelectedIndexChanged', EH, 'tscbZoom_SelectedIndexChanged')]),
], code=['GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;', 'ImageScalingSize = new System.Drawing.Size(20, 20);'],
    text=('toolStrip1', 'toolStrip1'),
    res={'Location': ('0, 0', P), 'Size': ('760, 27', S), 'TabIndex': ('1', 'int')})

preview = control('System.Windows.Forms.PrintPreviewControl', 'ppcPreview', code=['AutoZoom = true;', 'UseAntiAlias = true;'],
                  events=[('StartPageChanged', EH, 'ppcPreview_StartPageChanged')],
                  res={'Dock': ('Fill', 'Dock'), 'Location': ('0, 27', P), 'Size': ('760, 634', S), 'TabIndex': ('0', 'int')})

p_preview = control('System.Windows.Forms.Panel', 'pPreview', children=[preview, tool_strip],
                    res={'Dock': ('Fill', 'Dock'), 'Location': ('280, 0', P), 'Size': ('760, 661', S), 'TabIndex': ('1', 'int')})


def bottom_button(name, text, x, index, event, cancel=False):
    code = ['MinimumSize = new System.Drawing.Size(88, 27);']
    if cancel:
        code.append('DialogResult = System.Windows.Forms.DialogResult.Cancel;')
    events = [('Click', EH, event)] if event else []
    return control('ExControls.ExButton', name, text=text, code=code, events=events, res=at(x, 6, 88, 27, index, autosize=True))


buttons = control('System.Windows.Forms.FlowLayoutPanel', 'flpButtons', children=[
    bottom_button('bClose', ('Zavrieť', 'Zavřít'), 949, 3, None, cancel=True),
    bottom_button('bPrint', ('Tlačiť...', 'Tisknout...'), 855, 0, 'bPrint_Click'),
    bottom_button('bPdf', ('Uložiť PDF...', 'Uložit PDF...'), 761, 1, 'bPdf_Click'),
    bottom_button('bExport', ('Uložiť tabuľku...', 'Uložit tabulku...'), 667, 2, 'bExport_Click'),
], code=['FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;'],
    res={'AutoSize': ('True', 'bool'), 'Dock': ('Bottom', 'Dock'), 'Location': ('0, 661', P), 'Size': ('1040, 39', S), 'TabIndex': ('2', 'int'),
         'Padding': ('3, 3, 3, 3', 'Padding')})

form = control('System.Windows.Forms.Form', 'FPrintSheet', children=[p_preview, p_options, buttons],
               events=[('Load', EH, 'FPrintSheet_Load')])

generate(form, 'ToolsCore.Forms.Print', OUT, 'System.Windows.Forms.Form', form_code=[
    'AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);',
    'AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;',
    'CancelButton = this.bClose;',
    'ClientSize = new System.Drawing.Size(1040, 700);',
    'MinimizeBox = false;',
    'MinimumSize = new System.Drawing.Size(760, 560);',
    'ShowIcon = false;',
    'ShowInTaskbar = false;',
    'StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;',
], form_res={}, form_text=('Tlač', 'Tisk'))
print('ok')
