using System;
using NUnit.Framework;
using System.Collections.Generic;
using Vts.Common;
using Vts.IO;
using Vts.MonteCarlo;
using Vts.MonteCarlo.Tissues;

namespace Vts.Test.MonteCarlo.Tissues
{
    [TestFixture]
    public class MultiEllipsoidTissueInputTests
    {
        /// <summary>
        /// List of temporary files created by these unit tests
        /// </summary>
        private readonly List<string> _listOftestGeneratedFiles = ["MultiLayerTissue.txt"];

        /// <summary>
        /// Clear all generated folders and files
        /// </summary>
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
            var i = new MultiEllipsoidTissueInput();
            var ellipsoids = i.EllipsoidRegions;
            var layers = i.LayerRegions;
            Assert.That(ellipsoids[0].Center.X, Is.EqualTo(10.0));
            Assert.That(ellipsoids[0].Center.Y, Is.EqualTo(0.0));
            Assert.That(ellipsoids[0].Center.Z, Is.EqualTo(10.0)); 
            Assert.That(ellipsoids[1].Center.X, Is.EqualTo(0.0));
            Assert.That(ellipsoids[1].Center.Y, Is.EqualTo(0.0));
            Assert.That(ellipsoids[1].Center.Z, Is.EqualTo(40.0));
            Assert.That(layers[1].Center.Z, Is.EqualTo(25.0));
        }

        /// <summary>
        /// verify MultiEllipsoidTissueInput deserializes correctly
        /// </summary>
        [Test]
        public void Validate_deserialized_class_is_correct()
        {
            var i = new MultiEllipsoidTissueInput(
                [
                    new EllipsoidTissueRegion(new Position(0, 0, 1), 0.5, 0.5, 0.5,
                            new OpticalProperties(0.05, 1.0, 0.8, 1.4),
                            "HenyeyGreensteinKey4"),
                        new EllipsoidTissueRegion(new Position(0, 1, 0), 0.25, 0.25, 0.25,
                            new OpticalProperties(0.05, 1.0, 0.8, 1.4),
                            "HenyeyGreensteinKey5")

                ],
                [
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

            Assert.That(i.EllipsoidRegions[1].RegionOP.Mus, Is.EqualTo(iCloned.EllipsoidRegions[1].RegionOP.Mus));
            Assert.That(i.Regions[1].RegionOP.Mus, Is.EqualTo(iCloned.Regions[1].RegionOP.Mus));
        }

        /// <summary>
        /// Verify MultiEllipsoidTissueInput deserializes when using FileIO
        /// </summary>
        [Test]
        public void Validate_deserialized_class_is_correct_when_using_FileIO()
        {
            var i = new MultiEllipsoidTissueInput(
                [
                    new EllipsoidTissueRegion(new Position(0, 0, 1), 0.5, 0.5, 0.5,
                            new OpticalProperties(0.05, 1.0, 0.8, 1.4),
                            "HenyeyGreensteinKey4"),
                        new EllipsoidTissueRegion(new Position(0, 1, 0), 0.25, 0.25, 0.25,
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
            var iCloned = FileIO.ReadFromJson<MultiEllipsoidTissueInput>("MultiLayerTissue.txt");

            Assert.That(i.EllipsoidRegions[1].RegionOP.Mus, Is.EqualTo(iCloned.EllipsoidRegions[1].RegionOP.Mus));
            Assert.That(i.Regions[1].RegionOP.Mus, Is.EqualTo(iCloned.Regions[1].RegionOP.Mus));
        }

        /// <summary>
        /// Verify CreateTissue generates ITissue
        /// </summary>
        [Test]
        public void Verify_CreateTissue_creates_class()
        {
            var ti = new MultiEllipsoidTissueInput(
            [
                new EllipsoidTissueRegion(new Position(0, 0, 1), 0.5, 0.5, 0.5,
                    new OpticalProperties(0.05, 1.0, 0.8, 1.4),
                    "HenyeyGreensteinKey4"),
                new EllipsoidTissueRegion(new Position(0, 1, 0), 0.25, 0.25, 0.25,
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
            Assert.That(ti.CreateTissue(
                AbsorptionWeightingType.Discrete,
                new Dictionary<string, IPhaseFunction>(),
                0.0), Is.InstanceOf<ITissue>());
        }
    }
}
