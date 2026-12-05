"""Panel Porovnanie (vysledok porovnania dvoch grafikonov v hlavnom okne): ToolsCore/Forms/Compare/CompareView.Designer.cs,
.resx, .cs.resx. Navrh pri Segoe UI 9 (7x15).

Generator okien formgen.py je v GVXEditor/tools (repozitare su vedla seba ako v INISSTools). Panel vznikol tymto
skriptom; kym sa Designer.cs neupravi rucne, zmeny patria sem a panel sa vygeneruje znova.
"""
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, '..', '..', 'GVXEditor', 'tools'))
from formgen import column, control, generate, item

OUT = os.path.join(HERE, '..', 'ToolsCore', 'Forms', 'Compare')
ICONS = 'ToolsCore.Icons.'
EH = 'System.EventHandler'
P = 'System.Drawing.Point'
S = 'System.Drawing.Size'


# filter druhu zmeny ako filtre zavaznosti v paneli Analyza: prepinac s ikonou a poctom (text nastavuje kod)
def kind(name, tip, icon):
    return item(ICONS + 'IconToolStripButton', name, code=[
        'Checked = true;',
        'CheckOnClick = true;',
        'CheckState = System.Windows.Forms.CheckState.Checked;',
        'DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;',
        f'IconName = "{icon}";',
    ], text=('', ''), tooltip=tip, events=[('CheckedChanged', EH, 'Filter_Changed')])


def action(name, text, icon, handler, image_only=False):
    style = 'Image' if image_only else 'ImageAndText'
    return item(ICONS + 'IconToolStripButton', name, code=[
        f'DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.{style};',
        f'IconName = "{icon}";',
    ], text=text, events=[('Click', EH, handler)])


def combo(name):
    return item('ExControls.ExToolStripComboBox', name, code=['DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;'],
                res={'Size': ('150, 25', S)}, events=[('SelectedIndexChanged', EH, 'Filter_Changed')])


tool_strip = control('System.Windows.Forms.ToolStrip', 'tsCompare', items=[
    action('tsbCompare', ('Porovnať...', 'Porovnat...'), 'compare', 'tsbCompare_Click'),
    action('tsbRefresh', ('Porovnať znova', 'Porovnat znovu'), 'rerun', 'tsbRefresh_Click', image_only=True),
    item('System.Windows.Forms.ToolStripSeparator', 'tssCompare1'),
    kind('tsbAdded', ('Zobraziť pridané', 'Zobrazit přidané'), 'add'),
    kind('tsbRemoved', ('Zobraziť zrušené', 'Zobrazit zrušené'), 'delete'),
    kind('tsbChanged', ('Zobraziť zmenené', 'Zobrazit změněné'), 'edit'),
    item('System.Windows.Forms.ToolStripSeparator', 'tssCompare2'),
    item('System.Windows.Forms.ToolStripLabel', 'tslArea', text=('Oblasť:', 'Oblast:')),
    combo('tscbArea'),
    item('System.Windows.Forms.ToolStripLabel', 'tslStation', text=('Stanica:', 'Stanice:')),
    combo('tscbStation'),
    item('System.Windows.Forms.ToolStripSeparator', 'tssCompare3'),
    action('tsbSave', ('Uložiť tabuľku...', 'Uložit tabulku...'), 'document-table', 'tsbSave_Click', image_only=True),
    action('tsbPrint', ('Tlačiť...', 'Tisknout...'), 'print', 'tsbPrint_Click', image_only=True),
    item('System.Windows.Forms.ToolStripLabel', 'tslStatus', text=('', '')),
], code=['GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;', 'ImageScalingSize = new System.Drawing.Size(16, 16);',
         'Padding = new System.Windows.Forms.Padding(3, 0, 1, 0);'],
    text=('toolStrip1', 'toolStrip1'),
    res={'Location': ('0, 0', P), 'Size': ('1000, 25', S), 'TabIndex': ('1', 'int')})

GRID = [
    'AllowUserToAddRows = false;',
    'AllowUserToDeleteRows = false;',
    'AllowUserToResizeRows = false;',
    'ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;',
    'MultiSelect = false;',
    'ReadOnly = true;',
    'RowHeadersVisible = false;',
    'SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;',
]

items = control('System.Windows.Forms.DataGridView', 'dgvItems', init=True, columns=[
    column('cKind', ('', ''), None, 32, image=True),
    column('cArea', ('Oblasť', 'Oblast'), 'Area', 110),
    column('cTitle', ('Položka', 'Položka'), 'Title', 170),
    column('cStation', ('Stanica', 'Stanice'), 'Station', 140),
    column('cSummary', ('Zmenené údaje', 'Změněné údaje'), 'Summary', 200, fill=True, min_width=80),
], events=[('CellDoubleClick', 'System.Windows.Forms.DataGridViewCellEventHandler', 'dgvItems_CellDoubleClick'),
           ('CellFormatting', 'System.Windows.Forms.DataGridViewCellFormattingEventHandler', 'dgvItems_CellFormatting'),
           ('KeyDown', 'System.Windows.Forms.KeyEventHandler', 'dgvItems_KeyDown'),
           ('SelectionChanged', EH, 'dgvItems_SelectionChanged')], code=GRID,
    res={'Dock': ('Fill', 'Dock'), 'Location': ('0, 0', P), 'Size': ('600, 195', S), 'TabIndex': ('0', 'int')})

changes = control('System.Windows.Forms.DataGridView', 'dgvChanges', init=True, columns=[
    column('cField', ('Údaj', 'Údaj'), 'Field', 150),
    column('cOld', ('Pôvodne', 'Původně'), 'Old', 110, fill=True, min_width=60),
    column('cNew', ('Teraz', 'Nyní'), 'New', 110, fill=True, min_width=60),
], code=GRID, res={'Dock': ('Fill', 'Dock'), 'Location': ('0, 0', P), 'Size': ('396, 195', S), 'TabIndex': ('0', 'int')})

split = control('System.Windows.Forms.SplitContainer', 'scCompare', init=True, panel1=[items], panel2=[changes],
                code=['SplitterDistance = 600;'],
                res={'Dock': ('Fill', 'Dock'), 'Location': ('0, 25', P), 'Size': ('1000, 195', S), 'TabIndex': ('0', 'int')})

view = control('System.Windows.Forms.UserControl', 'CompareView', children=[split, tool_strip])

generate(view, 'ToolsCore.Forms.Compare', OUT, 'System.Windows.Forms.UserControl', form_code=[
    'AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);',
    'AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;',
], form_res={'Size': ('1000, 220', S)}, form_text=('', ''))
print('ok')
