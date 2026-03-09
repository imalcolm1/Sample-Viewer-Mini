using Esri.ArcGISRuntime.Geometry;
using Esri.ArcGISRuntime.Mapping;
using Esri.ArcGISRuntime.Toolkit.UI;
using System.Windows.Controls;

namespace SampleViewerMini.Samples
{
    [SampleName("Basemap gallery")]
    public partial class BasemapGallerySceneViewAppearanceSample : UserControl
    {
        public BasemapGallerySceneViewAppearanceSample()
        {
            InitializeComponent();

            var scene = new Scene(BasemapStyle.ArcGISStreets);
            scene.InitialViewpoint = new Viewpoint(new MapPoint(-118.263, 34.045, SpatialReferences.Wgs84), 10000);
            MySceneView.Scene = scene;
        }
    }
}
