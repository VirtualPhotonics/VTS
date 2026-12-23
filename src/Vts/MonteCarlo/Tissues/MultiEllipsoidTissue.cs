using System.Collections.Generic;
using System.Runtime.Serialization;
using Vts.Common;

namespace Vts.MonteCarlo.Tissues
{
    /// <summary>
    /// Implements ITissueInput.  Defines input to MultiEllipsoidTissue class.
    /// Defines a tissue geometry comprised of a list of ellipsoids with axes aligned with Cartesian axes,
    /// embedded within *multiple* (non-air) layers of a layered slab.  An example would be a two layer
    /// phantom with multiple ellipsoids in each layer. The layers are assumed to be infinite in the
    /// x and y directions. The ellipsoids can be located anywhere within the layers, but can not
    /// overlap with each other or with the layer boundaries.  The tissue is assumed to be
    /// surrounded by air above and below, which must be specified as the first and last layers in the
    /// list of LayerTissueRegion objects.
    /// </summary>
    public class MultiEllipsoidTissueInput : TissueInput, ITissueInput
    {
        /// <summary>
        /// allows definition of single ellipsoid tissue
        /// </summary>
        /// <param name="ellipsoidRegions">ellipsoid region specification</param>
        /// <param name="layerRegions">tissue layer specification</param>
        public MultiEllipsoidTissueInput(ITissueRegion[] ellipsoidRegions, ITissueRegion[] layerRegions)
        {
            TissueType = "MultiEllipsoid";
            EllipsoidRegions = ellipsoidRegions;
            LayerRegions = layerRegions;
            Regions = [.. layerRegions, .. ellipsoidRegions];
            RegionPhaseFunctionInputs = new Dictionary<string, IPhaseFunctionInput>();
        }

        /// <summary>
        /// SingleEllipsoidTissueInput default constructor provides homogeneous tissue with single ellipsoid
        /// with radius 0.5mm and center (0,0,1)
        /// </summary>
        public MultiEllipsoidTissueInput()
            : this(
                [
                    new EllipsoidTissueRegion(
                        new Position(10, 0, 10),
                        5.0,
                        1.0,
                        5.0,
                        new OpticalProperties(0.1, 1.0, 0.8, 1.4),
                        "HenyeyGreensteinKey4"),
                    new EllipsoidTissueRegion(
                        new Position(0, 0, 40),
                        5.0,
                        0,
                        5.0,
                        new OpticalProperties(0.05, 1.0, 0.8, 1.4),
                        "HenyeyGreensteinKey5")
                ],
                [
                    new LayerTissueRegion(
                        new DoubleRange(double.NegativeInfinity, 0.0),
                        new OpticalProperties( 0.0, 1e-10, 1.0, 1.0),
                        "HenyeyGreensteinKey1"),
                    new LayerTissueRegion(
                        new DoubleRange(0.0, 50.0),
                        new OpticalProperties(0.01, 1.0, 0.8, 1.4),
                        "HenyeyGreensteinKey2"),
                    new LayerTissueRegion(
                        new DoubleRange(100.0, double.PositiveInfinity),
                        new OpticalProperties( 0.0, 1e-10, 1.0, 1.0),
                        "HenyeyGreensteinKey3")
                ])
        {  
            RegionPhaseFunctionInputs.Add("HenyeyGreensteinKey1", new HenyeyGreensteinPhaseFunctionInput());
            RegionPhaseFunctionInputs.Add("HenyeyGreensteinKey2", new HenyeyGreensteinPhaseFunctionInput());
            RegionPhaseFunctionInputs.Add("HenyeyGreensteinKey3", new HenyeyGreensteinPhaseFunctionInput());
            RegionPhaseFunctionInputs.Add("HenyeyGreensteinKey4", new HenyeyGreensteinPhaseFunctionInput());
            RegionPhaseFunctionInputs.Add("HenyeyGreensteinKey5", new HenyeyGreensteinPhaseFunctionInput());
        }

        /// <summary>
        /// regions of tissue (layers and ellipsoid)
        /// </summary>
        [IgnoreDataMember]
        public ITissueRegion[] Regions { get; private set; }

        /// <summary>
        /// tissue ellipsoid regions
        /// </summary>
        public ITissueRegion[] EllipsoidRegions
        {
            get;
            set
            {
                field = value;
                if (LayerRegions != null) Regions = [.. LayerRegions, .. field];
            }
        }

        /// <summary>
        /// tissue layer regions
        /// </summary>
        public ITissueRegion[] LayerRegions
        {
            get;
            set
            {
                field = value;
                if (EllipsoidRegions != null) Regions = [.. field, .. EllipsoidRegions];
            }
        }

        /// <summary>
        /// dictionary of region phase function inputs
        /// </summary>
        public IDictionary<string, IPhaseFunctionInput> RegionPhaseFunctionInputs { get; set; }
        

        /// <summary>
        /// Required factory method to create the corresponding 
        /// ITissue based on the ITissueInput data
        /// </summary>
        /// <param name="awt">Absorption Weighting Type</param>
        /// <param name="regionPhaseFunctions">Phase function dictionary</param>
        /// <param name="russianRouletteWeightThreshold">Russian Roulette Weight Threshold</param>
        public ITissue CreateTissue(AbsorptionWeightingType awt, IDictionary<string, IPhaseFunction> regionPhaseFunctions, double russianRouletteWeightThreshold)
        {
            var t = new MultiInclusionTissue(EllipsoidRegions, LayerRegions);

            t.Initialize(awt, regionPhaseFunctions, russianRouletteWeightThreshold);

            return t;
        }
     
    }
}
