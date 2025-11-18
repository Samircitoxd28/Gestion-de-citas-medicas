using Syncfusion.Maui.Toolkit.Charts;

namespace Gestion_de_citas_medicas.Pages.Controls
{
    public class LegendExt : ChartLegend
    {
        protected override double GetMaximumSizeCoefficient()
        {
            return 0.5;
        }
    }
}
