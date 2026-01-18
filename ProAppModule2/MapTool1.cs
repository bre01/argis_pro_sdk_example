using ArcGIS.Core.CIM;
using ArcGIS.Core.Data;
using ArcGIS.Core.Geometry;
using ArcGIS.Desktop.Catalog;
using ArcGIS.Desktop.Core;
using ArcGIS.Desktop.Editing;
using ArcGIS.Desktop.Extensions;
using ArcGIS.Desktop.Framework;
using ArcGIS.Desktop.Framework.Contracts;
using ArcGIS.Desktop.Framework.Dialogs;
using ArcGIS.Desktop.Framework.Threading.Tasks;
using ArcGIS.Desktop.Internal.Core.Assistant;
using ArcGIS.Desktop.Internal.Mapping.Labeling.Ribbon;
using ArcGIS.Desktop.KnowledgeGraph;
using ArcGIS.Desktop.Layouts;
using ArcGIS.Desktop.Mapping;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
namespace ProAppModule2
{
    internal class MapTool1 : MapTool
    {
        public MapTool1()
        {
            IsSketchTool = true;
            SketchType = SketchGeometryType.Rectangle;
            SketchOutputMode = SketchOutputMode.Map;
        }

        protected override Task OnToolActivateAsync(bool active)
        {
            return base.OnToolActivateAsync(active);
        }

        protected override Task<bool> OnSketchCompleteAsync(Geometry geometry)
        {
            return base.OnSketchCompleteAsync(geometry);
        }
        /* maybe deprecated?
        protected async override Task OnToolMouseDownAsync(MapViewMouseButtonEventArgs e ) 
        {

        }
        */
        protected override void OnToolMouseDown(MapViewMouseButtonEventArgs args)
        {
            args.Handled = true;

        }
        protected async override Task HandleMouseDownAsync(MapViewMouseButtonEventArgs args)
        {
            var vm = FrameworkApplication.DockPaneManager.Find("ProAppModule2_Dockpane1") as Dockpane1ViewModel;
            await QueuedTask.Run(() =>
            {
                MapPoint mapPoint = MapView.Active.ClientToMap(args.ClientPoint);
                SelectionSet features = MapView.Active.GetFeatures(mapPoint);
                if (features.Count > 0)
                {

                    vm.ResultMsg = $"图层： {features.ToDictionary().FirstOrDefault().Key.Name} | 选中要素数量： {features.Count}";
                }

            });
        }
    }
}
