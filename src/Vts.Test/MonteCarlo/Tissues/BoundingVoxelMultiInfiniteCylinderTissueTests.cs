using NUnit.Framework;
using System;
using System.Collections.Generic;
using Vts.Common;
using Vts.IO;
using Vts.MonteCarlo;
using Vts.MonteCarlo.PhaseFunctions;
using Vts.MonteCarlo.Tissues;

namespace Vts.Test.MonteCarlo.Tissues
{
    /// <summary>
    /// Unit tests for BoundingVoxelMultiInfiniteCylinderTissue: this has base class
    /// BoundedMultiInclusionTissue so methods in BoundedMultiInclusionTissue are tested in the
    /// BoundedMultiInclusionTissue unit tests.
    /// </summary>
    [TestFixture]
    public class BoundingVoxelMultiInfiniteCylinderTissueTests
    {
        /// <summary>
        /// Validate general constructor of Tissue for a one layer and two layer tissue voxel
        /// </summary>
        /// <summary>
        /// List of temporary files created by these unit tests
        /// </summary>
        private readonly List<string> _listOftestGeneratedFiles = ["MultiLayerTissue.txt"];

        [OneTimeSetUp]
        [OneTimeTearDown]
        public void Clear_folders_and_files()
        {
            foreach (var file in _listOftestGeneratedFiles)
            {
                FileIO.FileDelete(file);
            }
        }

        /// <summary>
        /// Test default constructor
        /// </summary>
        [Test]
        public void Validate_default_constructor()
        {
            var i = new BoundingVoxelMultiInfiniteCylinderTissueInput();
            var infiniteCylinders = i.InclusionRegions;
            var layers = i.LayerRegions;
            Assert.That(infiniteCylinders[0].Center.X, Is.EqualTo(0.0));
            Assert.That(infiniteCylinders[0].Center.Y, Is.EqualTo(0.0));
            Assert.That(infiniteCylinders[0].Center.Z, Is.EqualTo(1.0));
            Assert.That(infiniteCylinders[1].Center.X, Is.EqualTo(0.0));
            Assert.That(infiniteCylinders[1].Center.Y, Is.EqualTo(0.0));
            Assert.That(infiniteCylinders[1].Center.Z, Is.EqualTo(5.0));
            Assert.That(layers[1].Center.Z, Is.EqualTo(5.0));
            // verify order of regions in Regions property: layers then inclusions
            // then bounding voxel region
            Assert.That(i.Regions[0], Is.EqualTo(layers[0]));
            Assert.That(i.Regions[1], Is.EqualTo(layers[1]));
            Assert.That(i.Regions[2], Is.EqualTo(layers[2]));
            Assert.That(i.Regions[3], Is.EqualTo(infiniteCylinders[0]));
            Assert.That(i.Regions[4], Is.EqualTo(infiniteCylinders[1]));
            Assert.That(i.Regions[5], Is.EqualTo(i.VoxelRegion));
        }

        /// <summary>
        /// verify MultiInfiniteCylinderTissueInput deserializes correctly
        /// </summary>
        [Test]
        public void Validate_deserialized_class_is_correct()
        {
            var i = new BoundingVoxelMultiInfiniteCylinderTissueInput(
                new CaplessVoxelTissueRegion(
                    new DoubleRange(-1, 1, 2), // x range
                    new DoubleRange(-1, 1, 2), // y range
                    new DoubleRange(0, 100.0, 2),  // z range spans tissue
                    new OpticalProperties(0.01, 1.0, 0.8, 1.4),
                    "HenyeyGreensteinKey6"),
                [
                    new InfiniteCylinderTissueRegion(new Position(0, 0, 1), 0.5,
                            new OpticalProperties(0.05, 1.0, 0.8, 1.4),
                            "HenyeyGreensteinKey4"),
                        new InfiniteCylinderTissueRegion(new Position(0, 0, 2), 0.25,
                            new OpticalProperties(0.05, 1.0, 0.8, 1.4),
                            "HenyeyGreensteinKey5"),

                ], [
                    new LayerTissueRegion(
                            new DoubleRange(double.NegativeInfinity, 0.0),
                            new OpticalProperties(0.0, 1e-10, 1.0, 1.0),
                            "HenyeyGreensteinKey1"),
                        new LayerTissueRegion(
                            new DoubleRange(0.0, 100.0),
                            new OpticalProperties(0.01, 1.0, 0.8, 1.4),
                            "HenyeyGreensteinKey2"),
                        new LayerTissueRegion(
                            new DoubleRange(100.0, double.PositiveInfinity),
                            new OpticalProperties(0.0, 1e-10, 1.0, 1.0),
                            "HenyeyGreensteinKey3")
                ]
            );

            var iCloned = i.Clone();

            Assert.That(i.InclusionRegions[1].RegionOP.Mus, Is.EqualTo(iCloned.InclusionRegions[1].RegionOP.Mus));
            Assert.That(i.Regions[1].RegionOP.Mus, Is.EqualTo(iCloned.Regions[1].RegionOP.Mus));
        }

        /// <summary>
        /// Verify MultiInfiniteCylinderTissueInput deserializes when using FileIO
        /// </summary>
        [Test]
        public void Validate_deserialized_class_is_correct_when_using_FileIO()
        {
            var i = new BoundingVoxelMultiInfiniteCylinderTissueInput(
                new CaplessVoxelTissueRegion(
                    new DoubleRange(-1, 1, 2), // x range
                    new DoubleRange(-1, 1, 2), // y range
                    new DoubleRange(0, 100.0, 2),  // z range spans tissue
                    new OpticalProperties(0.01, 1.0, 0.8, 1.4),
                    "HenyeyGreensteinKey6"),
                [
                    new InfiniteCylinderTissueRegion(new Position(0, 0, 1), 0.5,
                            new OpticalProperties(0.05, 1.0, 0.8, 1.4),
                            "HenyeyGreensteinKey4"),
                        new InfiniteCylinderTissueRegion(new Position(0, 1, 0),0.25,
                            new OpticalProperties(0.05, 1.0, 0.8, 1.4),
                            "HenyeyGreensteinKey5")

                ], [
                    new LayerTissueRegion(
                            new DoubleRange(double.NegativeInfinity, 0.0),
                            new OpticalProperties(0.0, 1e-10, 1.0, 1.0),
                            "HenyeyGreensteinKey1"),
                        new LayerTissueRegion(
                            new DoubleRange(0.0, 100.0),
                            new OpticalProperties(0.01, 1.0, 0.8, 1.4),
                            "HenyeyGreensteinKey2"),
                        new LayerTissueRegion(
                            new DoubleRange(100.0, double.PositiveInfinity),
                            new OpticalProperties(0.0, 1e-10, 1.0, 1.0),
                            "HenyeyGreensteinKey3")
                ]
            );
            i.WriteToJson("MultiLayerTissue.txt");
            var iCloned = FileIO.ReadFromJson<BoundingVoxelMultiInfiniteCylinderTissueInput>("MultiLayerTissue.txt");

            Assert.That(i.InclusionRegions[1].RegionOP.Mus, Is.EqualTo(iCloned.InclusionRegions[1].RegionOP.Mus));
            Assert.That(i.Regions[1].RegionOP.Mus, Is.EqualTo(iCloned.Regions[1].RegionOP.Mus));
        }

        /// <summary>
        /// Verify CreateTissue generates ITissue
        /// </summary>
        [Test]
        public void Verify_CreateTissue_creates_class()
        {
            var i = new BoundingVoxelMultiInfiniteCylinderTissueInput(
                new CaplessVoxelTissueRegion(
                    new DoubleRange(-1, 1, 2), // x range
                    new DoubleRange(-1, 1, 2), // y range
                    new DoubleRange(0, 100.0, 2), // z range spans tissue
                    new OpticalProperties(0.01, 1.0, 0.8, 1.4),
                    "HenyeyGreensteinKey6"),
                [
                    new InfiniteCylinderTissueRegion(new Position(0, 0, 1), 0.5,
                        new OpticalProperties(0.05, 1.0, 0.8, 1.4),
                        "HenyeyGreensteinKey4"),
                    new InfiniteCylinderTissueRegion(new Position(0, 0, 2), 0.25,
                        new OpticalProperties(0.05, 1.0, 0.8, 1.4),
                        "HenyeyGreensteinKey5")

                ], [
                    new LayerTissueRegion(
                        new DoubleRange(double.NegativeInfinity, 0.0),
                        new OpticalProperties(0.0, 1e-10, 1.0, 1.0),
                        "HenyeyGreensteinKey1"),
                    new LayerTissueRegion(
                        new DoubleRange(0.0, 100.0),
                        new OpticalProperties(0.01, 1.0, 0.8, 1.4),
                        "HenyeyGreensteinKey2"),
                    new LayerTissueRegion(
                        new DoubleRange(100.0, double.PositiveInfinity),
                        new OpticalProperties(0.0, 1e-10, 1.0, 1.0),
                        "HenyeyGreensteinKey3")
                ]);
                i.RegionPhaseFunctionInputs.Add("HenyeyGreensteinKey1", new HenyeyGreensteinPhaseFunctionInput());
                i.RegionPhaseFunctionInputs.Add("HenyeyGreensteinKey2", new HenyeyGreensteinPhaseFunctionInput());
                i.RegionPhaseFunctionInputs.Add("HenyeyGreensteinKey3", new HenyeyGreensteinPhaseFunctionInput());
                i.RegionPhaseFunctionInputs.Add("HenyeyGreensteinKey4", new HenyeyGreensteinPhaseFunctionInput());
                i.RegionPhaseFunctionInputs.Add("HenyeyGreensteinKey5", new HenyeyGreensteinPhaseFunctionInput());

            Assert.That(i.CreateTissue(
                AbsorptionWeightingType.Discrete,
                new Dictionary<string, IPhaseFunction>(),
                0.0), Is.InstanceOf<ITissue>());
        }

    }
}
