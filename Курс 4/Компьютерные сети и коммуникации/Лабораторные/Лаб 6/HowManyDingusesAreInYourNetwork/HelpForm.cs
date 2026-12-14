using System;
using System.Data;
using System.Windows.Forms;

namespace HowManyDingusesAreInYourNetwork;

public partial class HelpForm : Form
{
    public HelpForm()
    {
        InitializeComponent();
        DataTable data = new();
        data.Columns.Add(new DataColumn("Наименован."));
        data.Columns.Add(new DataColumn("Макс. длина (м)"));
        data.Columns.Add(new DataColumn("PDV Левого (bt)"));
        data.Columns.Add(new DataColumn("PDV Среднего (bt)"));
        data.Columns.Add(new DataColumn("PDV Правого (bt)"));
        data.Columns.Add(new DataColumn("PDV кабеля (bt/м)"));
        data.Columns.Add(new DataColumn("PVV источника (bt)"));
        data.Columns.Add(new DataColumn("PVV промежуточ. (bt)"));
        foreach (var segmentType in SegmentTypes.Items)
        {
            data.Rows.Add([
                segmentType.Name,  
                segmentType.MaxLenght, 
                segmentType.NodePdv.Start,
                segmentType.NodePdv.Transit,
                segmentType.NodePdv.End,
                segmentType.CablePdv,
                segmentType.NodePvv.Emit,
                segmentType.NodePvv.Transit
            ]);
        }
        dataGridViewTypes.DataSource = data;
    }
}