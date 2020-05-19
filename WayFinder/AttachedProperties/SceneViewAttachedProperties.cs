using Esri.ArcGISRuntime.Mapping;
using Esri.ArcGISRuntime.UI.Controls;
using System;
using System.Windows;

namespace WayFinder
{
    public class CameraAttachedProperty : BaseAttachedProperty<CameraAttachedProperty, Camera>
    {
        public override void OnValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            if (!(sender is SceneView sceneView) || !(e.NewValue is Camera camera))
                return;

            sceneView.SetViewpointCameraAsync(camera, TimeSpan.FromSeconds(2));
        }
    }
}
