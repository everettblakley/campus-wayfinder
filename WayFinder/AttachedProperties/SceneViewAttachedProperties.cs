using Esri.ArcGISRuntime.Geometry;
using Esri.ArcGISRuntime.Mapping;
using Esri.ArcGISRuntime.UI;
using Esri.ArcGISRuntime.UI.Controls;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows;
using System.Windows.Documents;

namespace WayFinder
{
    /// <summary>
    /// Attached property for a <see cref="SceneView"/> that sets the viewpoint of the camera when changed
    /// </summary>
    public class CameraAttachedProperty : BaseAttachedProperty<CameraAttachedProperty, Camera>
    {
        public override void OnValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            if (!(sender is SceneView sceneView))
                return;

            // Get the new camera
            var newCamera = (Camera)e.NewValue;

            // Set the viewpoint camera to changed value, only if it's the first load
            if (e.OldValue == null)
                sceneView.SetViewpointCameraAsync(newCamera);
        }
    }

    /// <summary>
    /// Attached property for a <see cref="SceneView"/> that sets the graphics overlay when changed
    /// </summary>
    public class SceneEnvelopeProperty : BaseAttachedProperty<SceneEnvelopeProperty, Envelope>
    {
        public override void OnValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            if (!(sender is SceneView sceneView))
                return;

            // Case the args to an envelope
            var envelope = (Envelope)e.NewValue;

            // Get the field of view of the sceneview
            var fieldOfView = sceneView.FieldOfView;

            if (envelope.Extent != null)
            {
                Camera newCamera = Utilities.CalculateOptimalCameraPosition(envelope, fieldOfView);
                sceneView.SetViewpointCameraAsync(newCamera);
            }
        }
    }

    public class SceneLineSegmentProperty : BaseAttachedProperty<SceneLineSegmentProperty, LineSegment>
    {
        public override void OnValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            if (!(sender is SceneView sceneView))
                return;

            // Cast the args to a line segment
            var lineSegment = (LineSegment)e.NewValue;

            Camera newCamera = Utilities.CalculateOptimalCameraPosition(lineSegment, sceneView.FieldOfView);
            sceneView.SetViewpointCameraAsync(newCamera);
        }
    }
}
