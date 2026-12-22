using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Vts.IO;

namespace Vts.MonteCarlo.CommandLineApplication.Test
{
    [TestFixture]
    public class ProgramTests
    {
        // Note: needs to be kept current with SimulationInputProvider.  If an infile is added there,
        // it should be added here, EXCEPT if it relies on additional input.
        // Also! make sure ProgramTests.cs for MCPP listOfInfiles agrees so
        // that unit tests clean up after themselves.
        private readonly List<string> _listOfInfiles =
        [
            // in order that is in SimulationInputProvider
            "one_layer_all_detectors",
            "one_layer_ROfRho_FluenceOfRhoAndZ",
            "one_layer_FluenceOfRhoAndZ_RadianceOfRhoAndZAndAngle",
            "two_layer_ROfRho",
            "two_layer_ROfRho_TOfRho_with_databases",
            "ellip_FluenceOfRhoAndZ",
            "infinite_cylinder_AOfXAndYAndZ",
            "multi_concentric_infinite_cylinder_AOfXAndYAndZ",
            "multi_infinite_cylinder_AOfXAndYAndZ",
            "pMC_one_layer_ROfRho_DAW",
            "Gaussian_2D_source_one_layer_ROfRho",
            "Flat_2D_source_one_layer_ROfRho",
            "Flat_2D_Lambertian_source_one_layer_ROfRho_FluenceOfRhoAndZ",
            "Flat_2D_source_two_layer_bounded_AOfRhoAndZ",
            "Gaussian_line_source_one_layer_ROfXAndY",
            "two_layer_momentum_transfer_detectors",
            "voxel_ROfXAndY_FluenceOfXAndYAndZ",
            "three_layer_ReflectedTimeOfRhoAndSubregionHist",
            "embedded_directional_circular_source_ellip_tissue",
            "surface_fiber_detector",
            "slanted_recessed_fiber_detector",
            "fluorescence_emission_AOfXAndYAndZ_source_infinite_cylinder",
            "point_source_bounded_tissue"
            // missing image_source_one_layer_tissue_ROfXAndY,
            // ray_illumination_database_source_and_photon_emission_database_generator
        ];

        private readonly List<string> _listOfInfilesThatRequireExistingResultsToRun =
        [
            "fluorescenceEmissionAOfXAndYAndZSourceInfiniteCylinder"
        ];

        private readonly List<string> _listOfInfilesInResources =
        [
            "unit_test_one_layer_ROfRho_Mus_only",
            "unit_test_one_layer_ROfRho_Musp_only",
            "unit_test_one_layer_ROfRho_Musp_and_Mus_inconsistent"
        ];

        private readonly List<string> _listOfJsonInfilesInResources =
        [
            "infile_invalid.json",
            "infile_empty.json"
        ];

        /// <summary>
        /// Clear all previously generated folders and files, then regenerate sample infiles using "geninfiles" option.
        /// </summary>
        [OneTimeSetUp]
        public void Setup()
        {
            Clear_folders_and_files();
            // generate sample infiles because unit tests below rely on infiles being generated
            var arguments = new[] { "geninfiles" };
            Program.Main(arguments);
            var assembly = Assembly.GetExecutingAssembly();
            var name = assembly.FullName;
            if (name == null) return;
            var filename = "infile_invalid.json";
            var resourceName = assembly.GetManifestResourceNames().Single(n => n.EndsWith(filename));
            FileIO.CopyFileFromEmbeddedResources(resourceName, filename, name);
            filename = "infile_empty.json";
            resourceName = assembly.GetManifestResourceNames().Single(n => n.EndsWith(filename));
            FileIO.CopyFileFromEmbeddedResources(resourceName, filename, name);
        }

        /// <summary>
        /// Clear all previously generated folders and files.
        /// </summary>
        [OneTimeTearDown]
        public void Clear_folders_and_files()
        {
            // delete any previously generated infiles to test that "geninfiles" option creates them
            foreach (var infile in _listOfInfiles)
            {
                if (File.Exists("infile_" + infile + ".txt"))
                {
                    File.Delete("infile_" + infile + ".txt");
                }

                if (Directory.Exists(infile))
                {
                    Directory.Delete(infile, true);
                }
            }
            foreach (var infile in _listOfInfilesThatRequireExistingResultsToRun)
            {
                if (File.Exists("infile_" + infile + ".txt"))
                {
                    File.Delete("infile_" + infile + ".txt");
                }

                if (Directory.Exists(infile))
                {
                    Directory.Delete(infile, true);
                }
            }
            foreach (var infile in _listOfInfilesInResources)
            {
                if (File.Exists("infile_" + infile + ".txt"))
                {
                    File.Delete("infile_" + infile + ".txt");
                }

                if (Directory.Exists(infile))
                {
                    Directory.Delete(infile, true);
                }
            }

            foreach (var file in _listOfJsonInfilesInResources.Where(file => File.Exists(file)))
            {
                File.Delete(file);
            }

            if (Directory.Exists("one_layer_ROfRho_FluenceOfRhoAndZ_mua1_0.01"))
            {
                Directory.Delete("one_layer_ROfRho_FluenceOfRhoAndZ_mua1_0.01", true);
            }

            if (Directory.Exists("one_layer_ROfRho_FluenceOfRhoAndZ_mua1_0.02"))
            {
                Directory.Delete("one_layer_ROfRho_FluenceOfRhoAndZ_mua1_0.02", true);
            }

            if (Directory.Exists("one_layer_ROfRho_FluenceOfRhoAndZ_mua1_0.03"))
            {
                Directory.Delete("one_layer_ROfRho_FluenceOfRhoAndZ_mua1_0.03", true);
            }

            if (Directory.Exists("one_layer_ROfRho_FluenceOfRhoAndZ_mua1_0.01_mus1_1"))
            {
                Directory.Delete("one_layer_ROfRho_FluenceOfRhoAndZ_mua1_0.01_mus1_1", true);
            }

            if (Directory.Exists("one_layer_ROfRho_FluenceOfRhoAndZ_mua1_0.03_mus1_1"))
            {
                Directory.Delete("one_layer_ROfRho_FluenceOfRhoAndZ_mua1_0.03_mus1_1", true);
            }

            if (Directory.Exists("one_layer_ROfRho_FluenceOfRhoAndZ_mua1_0.01_mus1_1.2"))
            {
                Directory.Delete("one_layer_ROfRho_FluenceOfRhoAndZ_mua1_0.01_mus1_1.2", true);
            }

            if (Directory.Exists("one_layer_ROfRho_FluenceOfRhoAndZ_mua1_0.03_mus1_1.2"))
            {
                Directory.Delete("one_layer_ROfRho_FluenceOfRhoAndZ_mua1_0.03_mus1_1.2", true);
            }

            if (Directory.Exists("one_layer_ROfRho_FluenceOfRhoAndZ_nphot_10"))
            {
                Directory.Delete("one_layer_ROfRho_FluenceOfRhoAndZ_nphot_10", true);
            }

            if (Directory.Exists("one_layer_ROfRho_FluenceOfRhoAndZ_nphot_20"))
            {
                Directory.Delete("one_layer_ROfRho_FluenceOfRhoAndZ_nphot_20", true);
            }

            if (Directory.Exists("myResults_mua1_0.01"))
            {
                Directory.Delete("myResults_mua1_0.01", true);
            }

            if (Directory.Exists("myResults_mua1_0.02"))
            {
                Directory.Delete("myResults_mua1_0.02", true);
            }

            if (Directory.Exists("myResults_mua1_0.03"))
            {
                Directory.Delete("myResults_mua1_0.03", true);
            }

            if (Directory.Exists("one_layer_ROfRho_Mus_only"))
            {
                Directory.Delete("one_layer_ROfRho_Mus_only", true);
            }

            var currentPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            FolderCleanup.DeleteDirectoryContaining(currentPath, "two_layer_ROfRho_mua1");
            FolderCleanup.DeleteDirectoryContaining(currentPath, "one_layer_ROfRho_FluenceOfRhoAndZ_seed");

        }

        /// <summary>
        /// Test to verify "geninfiles" option works successfully. 
        /// </summary>
        [Test]
        public void Validate_geninfiles_option_generates_all_infiles()
        {
            foreach (var infile in _listOfInfiles)
            {
                Assert.That(File.Exists("infile_" + infile + ".txt"), Is.True);
            }
        }

        /// <summary>
        /// Test to verify infiles generated run successfully
        /// </summary>
        [Test]
        public void Validate_infiles_generated_using_geninfiles_option_run_successfully()
        {
            foreach (var result in _listOfInfiles.Select(infile => (string[])["infile=" + "infile_" + infile + ".txt"]).Select(arguments => Program.Main(arguments)))
            {
                Assert.That(result == 0, Is.True);
            }
        }

        /// <summary>
        /// Test to verify infiles generated run successfully
        /// </summary>
        [Test]
        public void Validate_multiple_infiles_run_successfully()
        {
            var arguments = new[] { "infiles=infile_one_layer_ROfRho_FluenceOfRhoAndZ.txt,infile_two_layer_ROfRho.txt" };

            var result = Program.Main(arguments);
            Assert.That(result == 0, Is.True);
        }

        /// <summary>
        /// Test to verify correct folder name created for output
        /// </summary>
        [Test]
        public void Validate_output_folder_name_when_using_geninfile_infile()
        {
            var arguments = new[] { "infile=infile_one_layer_ROfRho_FluenceOfRhoAndZ.txt" };
            Program.Main(arguments);
            Assert.That(Directory.Exists("one_layer_ROfRho_FluenceOfRhoAndZ"), Is.True);
            // verify infile gets written to output folder
            Assert.That(File.Exists("one_layer_ROfRho_FluenceOfRhoAndZ/one_layer_ROfRho_FluenceOfRhoAndZ.txt"), Is.True);
        }

        /// <summary>
        /// Test to verify correct parameter sweep folder names created for output
        /// </summary>
        [Test]
        public void Validate_parameter_sweep_folder_names_when_using_geninfile_infile_and_paramsweep()
        {
            // the following string does not work because it sweeps 0.01, 0.03 due to round
            // off error in MonteCarloSetup
            //string[] arguments = new string[] { "paramsweepdelta=mua1,0.01,0.03,0.01" }
            var arguments = new[]
                {"infile=infile_one_layer_ROfRho_FluenceOfRhoAndZ.txt", "paramsweep=mua1,0.01,0.03,3"};
            // use the following string to check smaller parameter values
            //string[] arguments = new string[]
            //    {"infile=infile_one_layer_ROfRho_FluenceOfRhoAndZ.txt", "paramsweep=mus1,0.0001,0.0003,3"}
            Program.Main(arguments);
            // the default infile.txt that is used has OutputName="results"
            Assert.That(Directory.Exists("one_layer_ROfRho_FluenceOfRhoAndZ_mua1_0.01"), Is.True);
            Assert.That(Directory.Exists("one_layer_ROfRho_FluenceOfRhoAndZ_mua1_0.02"), Is.True);
            Assert.That(Directory.Exists("one_layer_ROfRho_FluenceOfRhoAndZ_mua1_0.03"), Is.True);
        }

        /// <summary>
        /// Test to verify correct parameter sweep folder names created for output when paramsweeplist is used
        /// </summary>
        [Test]
        public void Validate_parameter_sweep_folder_names_when_using_genfile_infile_and_paramsweeplist()
        {
            // the following string does not work because it sweeps 0.01, 0.03 due to round
            // off error in MonteCarloSetup
            //string[] arguments = new string[] { "paramsweepdelta=mua1,0.01,0.03,0.01" }
            var arguments = new[]
                {"infile=infile_one_layer_ROfRho_FluenceOfRhoAndZ.txt", "paramsweeplist=mua1,3,0.01,0.02,0.03"};
            Program.Main(arguments);
            // the default infile.txt that is used has OutputName="results"
            Assert.That(Directory.Exists("one_layer_ROfRho_FluenceOfRhoAndZ_mua1_0.01"), Is.True);
            Assert.That(Directory.Exists("one_layer_ROfRho_FluenceOfRhoAndZ_mua1_0.02"), Is.True);
            Assert.That(Directory.Exists("one_layer_ROfRho_FluenceOfRhoAndZ_mua1_0.03"), Is.True);
        }

        /// <summary>
        /// Test to verify 2D parameter sweep works correctly.
        /// Note, 3D parameter sweeps work correctly too, no unit test yet.
        /// </summary>
        [Test]
        public void Validate_parameter_sweep_folder_names_for_2D_parameter_sweep()
        {
            var arguments = new[]
            {
                "infile=infile_one_layer_ROfRho_FluenceOfRhoAndZ.txt",
                "paramsweep=mua1,0.01,0.03,2",
                "paramsweep=mus1,1.0,1.2,2"
            };
            Program.Main(arguments);
            Assert.That(Directory.Exists("one_layer_ROfRho_FluenceOfRhoAndZ_mua1_0.01_mus1_1"), Is.True);
            Assert.That(Directory.Exists("one_layer_ROfRho_FluenceOfRhoAndZ_mua1_0.03_mus1_1"), Is.True);
            Assert.That(Directory.Exists("one_layer_ROfRho_FluenceOfRhoAndZ_mua1_0.01_mus1_1.2"), Is.True);
            Assert.That(Directory.Exists("one_layer_ROfRho_FluenceOfRhoAndZ_mua1_0.03_mus1_1.2"), Is.True);
        }

        /// <summary>
        /// Test to verify N sweep
        /// </summary>
        [Test]
        public void Validate_parameter_sweep_folder_names_for_parameter_sweep_of_N()
        {
            var arguments = new[]
            {
                "infile=infile_one_layer_ROfRho_FluenceOfRhoAndZ.txt", "paramsweep=nphot,10,20,2"
            };
            Program.Main(arguments);
            Assert.That(Directory.Exists("one_layer_ROfRho_FluenceOfRhoAndZ_nphot_10"), Is.True);
            Assert.That(Directory.Exists("one_layer_ROfRho_FluenceOfRhoAndZ_nphot_20"), Is.True);
        }

        /// <summary>
        /// Test to verify Seed sweep using paramsweeplist
        /// </summary>
        [Test]
        public void Validate_parameter_sweep_delta_folder_names()
        {
            var arguments = new[]
            {
                "infile=infile_two_layer_ROfRho.txt",
                "paramsweepdelta=mua1,0.01,0.04,0.01",
                "paramsweepdelta=mus1,1.0,1.2,0.1"
            };
            Program.Main(arguments);
            Assert.That(Directory.Exists("two_layer_ROfRho_mua1_0.01_mus1_1.1"), Is.True);
            Assert.That(Directory.Exists("two_layer_ROfRho_mua1_0.02_mus1_1.2"), Is.True);
            Assert.That(Directory.Exists("two_layer_ROfRho_mua1_0.03_mus1_1.2"), Is.True);
            Assert.That(Directory.Exists("two_layer_ROfRho_mua1_0.04_mus1_1.2"), Is.True);
        }

        /// <summary>
        /// Test to verify Seed sweep using paramsweeplist
        /// </summary>
        [Test]
        public void Validate_parameter_sweep_folder_names_for_parameter_sweep_of_Seed()
        {
            var arguments = new[]
            {
                "infile=infile_one_layer_ROfRho_FluenceOfRhoAndZ.txt", "paramsweeplist=seed,2,-1,0"
            };
            Program.Main(arguments);
            Assert.That(Directory.Exists("one_layer_ROfRho_FluenceOfRhoAndZ_seed_-1"), Is.True);
            Assert.That(Directory.Exists("one_layer_ROfRho_FluenceOfRhoAndZ_seed_0"), Is.True);
        }

        /// <summary>
        /// Test to verify correct parameter sweep folder names created for output
        /// </summary>
        [Test]
        public void Validate_parameter_sweep_folder_names_when_specifying_outname()
        {
            // have to break up arg. strings, otherwise outname taken to be "myResults paramsweep..."
            var arguments = new[]
            {
                "infile=infile_one_layer_ROfRho_FluenceOfRhoAndZ.txt", "outname=myResults",
                "paramsweep=mua1,0.01,0.03,3"
            };
            Program.Main(arguments);
            // the default infile.txt that is used has OutputName="results" 
            // so following tests verify that that name got overwritten
            Assert.That(Directory.Exists("myResults_mua1_0.01"), Is.True);
            Assert.That(Directory.Exists("myResults_mua1_0.02"), Is.True);
            Assert.That(Directory.Exists("myResults_mua1_0.03"), Is.True);
        }

        /// <summary>
        /// Test to verify database gets generated for post-processing
        /// </summary>
        //can't get following to work because of the string problem
        [Test]
        public void Validate_database_generation()
        {
            // have to break up arg. strings, otherwise outname taken to be "myResults paramsweep..."
            var arguments = new[] { "infile=infile_pMC_one_layer_ROfRho_DAW.txt" };
            Program.Main(arguments);
            Assert.That(Directory.Exists("pMC_one_layer_ROfRho_DAW"), Is.True);
            Assert.That(File.Exists("pMC_one_layer_ROfRho_DAW/DiffuseReflectanceDatabase"), Is.True);
            Assert.That(File.Exists("pMC_one_layer_ROfRho_DAW/DiffuseReflectanceDatabase.txt"), Is.True);
            Assert.That(File.Exists("pMC_one_layer_ROfRho_DAW/CollisionInfoDatabase"), Is.True);
            Assert.That(File.Exists("pMC_one_layer_ROfRho_DAW/CollisionInfoDatabase.txt"), Is.True);
        }

        /// <summary>
        /// Test to verify that change (Jan 2019) to deserialization of infile to handle specification of
        /// 1) Mus only (no Musp)
        /// 2) Musp only (no Mus)
        /// 3) Mus and Musp specified but inconsistent
        /// </summary>
        [Test]
        public void Validate_deserialization_of_infile_for_Mus_only_specification()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var name = assembly.FullName;
            const string filename = "infile_unit_test_one_layer_ROfRho_Mus_only.txt";
            if (name != null)
            {
                var resourceName = assembly.GetManifestResourceNames().Single(n => n.EndsWith(filename));
                FileIO.CopyFileFromEmbeddedResources(resourceName, filename, name);
            }

            var arguments = new[] { $"infile={filename}" };
            Program.Main(arguments);
            Assert.That(Directory.Exists("unit_test_one_layer_ROfRho_Mus_only"), Is.True);
        }

        /// <summary>
        /// See summary above for 2)
        /// </summary>
        [Test]
        public void Validate_deserialization_of_infile_for_Musp_only_specification()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var name = assembly.FullName;
            const string filename = "infile_unit_test_one_layer_ROfRho_Musp_only.txt";
            if (name != null)
            {
                var resourceName = assembly.GetManifestResourceNames().Single(n => n.EndsWith(filename));
                FileIO.CopyFileFromEmbeddedResources(resourceName, filename, name);
            }
            var arguments = new[] { $"infile={filename}" };
            Program.Main(arguments);
            Assert.That(Directory.Exists("unit_test_one_layer_ROfRho_Musp_only"), Is.True);
        }

        /// <summary>
        /// See summary above for 3)
        /// </summary>
        [Test]
        public void Validate_deserialization_of_infile_for_Mus_and_Musp_inconsistent_specification()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var name = assembly.FullName;
            const string filename = "infile_unit_test_one_layer_ROfRho_Musp_and_Mus_inconsistent.txt";
            if (name != null)
            {
                var resourceName = assembly.GetManifestResourceNames().Single(n => n.EndsWith(filename));
                FileIO.CopyFileFromEmbeddedResources(resourceName, filename, name);
            }

            var arguments = new[]
                { $"infile={filename}" };

            Program.Main(arguments);
            Assert.That(Directory.Exists("unit_test_one_layer_ROfRho_Musp_and_Mus_inconsistent"), Is.True);
            var writtenInfile = SimulationInput.FromFile(
                $"unit_test_one_layer_ROfRho_Musp_and_Mus_inconsistent/unit_test_one_layer_ROfRho_Musp_and_Mus_inconsistent.txt");
            // infile specifies Mus=5.0 and Musp=1.2 with g=0.8
            // when there is inconsistency in Mus and Musp specification, code modifies Mus to conform to Musp
            // the following test verifies that Mus was modified accordingly
            Assert.That(Math.Abs(writtenInfile.TissueInput.Regions[1].RegionOP.Mus - 6.0), Is.LessThan( 1e-6));
        }

        /// <summary>
        /// Test to verify fluorescence emission infile runs successfully.  Test first runs MCCL with
        /// infile_infinite_cylinder_AOfXAndYAndZ.txt to generate absorbed energy result.  Then
        /// runs infile_fluorescenceEmissionAOfXAndYAndZSourceInfiniteCylinder.txt to read AOfXAndYAndZ
        /// results and generate emission source
        /// </summary>
        [Test]
        public void Validate_fluorescence_emission_infile_runs_successfully()
        {
            // run excitation simulation
            var arguments = new[] { "infile=infile_infinite_cylinder_AOfXAndYAndZ.txt" };
            Program.Main(arguments);
            Assert.That(Directory.Exists("infinite_cylinder_AOfXAndYAndZ"), Is.True);
            // verify infile and detector results gets written to output folder
            Assert.That(File.Exists("infinite_cylinder_AOfXAndYAndZ/infinite_cylinder_AOfXAndYAndZ.txt"), Is.True);
            Assert.That(File.Exists("infinite_cylinder_AOfXAndYAndZ/AOfXAndYAndZ"), Is.True);
            // run emission simulation
            arguments = ["infile=infile_fluorescence_emission_AOfXAndYAndZ_source_infinite_cylinder.txt"];
            Program.Main(arguments);
            Assert.That(Directory.Exists("fluorescence_emission_AOfXAndYAndZ_source_infinite_cylinder"), Is.True);
            Assert.That(File.Exists("fluorescence_emission_AOfXAndYAndZ_source_infinite_cylinder/ROfXAndY"), Is.True);
        }

        /// <summary>
        /// Test to verify output folder created when parallel processing invoked
        /// </summary>
        [Test]
        public void Validate_output_folder_created_when_parallel_processing_invoked()
        {
            var arguments = new[] // use infile that hasn't created folder in these tests
            {
                "infile=infile_two_layer_ROfRho.txt", "cpucount=4",
            };
            Program.Main(arguments);
            Assert.That(Directory.Exists("two_layer_ROfRho"), Is.True);
            // verify infile gets written to output folder
            Assert.That(File.Exists("two_layer_ROfRho/two_layer_ROfRho.txt"), Is.True);
        }

        /// <summary>
        /// Test to verify cpucount gets changed to 1 if infile specifies database
        /// </summary>
        [Test]
        public void Validate_cpucount_modified_to_1_if_infile_specifies_database()
        {
            var arguments = new[] // use infile that specifies database
            {
                "infile=infile_pMC_one_layer_ROfRho_DAW.txt", "cpucount=4",
            };
            Program.Main(arguments);
            Assert.That(Directory.Exists("pMC_one_layer_ROfRho_DAW"), Is.True);
        }

        /// <summary>
        /// This test relies on the attribute [Benchmark] applied to 
        /// ParallelMonteCarloSimulationRunSingleInParallel()
        /// Benchmark does not work with unit tests yet
        /// </summary>
        [Test]
        public void Run_Benchmark_for_timing()
        {
            var arguments = new[] // use infile that hasn't created folder in these tests
            {
                "infile=infile_two_layer_ROfRho.txt", "cpucount=4",
            };
        }

        /// <summary>
        /// Test invalid infile
        /// </summary>
        [Test]
        public void Test_Main_invalid_infile()
        {
            var arguments = new[] { "infile=infile_invalid.json" };

            var result = Program.Main(arguments);
            Assert.That(result, Is.EqualTo(2));
        }

        /// <summary>
        /// Test empty infile
        /// </summary>
        [Test]
        public void Test_Main_empty_infile()
        {
            var arguments = new[] { "infile=infile_empty.json" };

            var result = Program.Main(arguments);
            Assert.That(result, Is.EqualTo(1));
        }

        /// <summary>
        /// Test command line arguments
        /// </summary>
        [Test]
        public void PrintUsage_test()
        {
            var arguments = new[] { "undefined=true" };
            var result = Program.Main(arguments);
            Assert.That(result, Is.EqualTo(1));
        }

        /// <summary>
        /// Test command line "help" option
        /// </summary>
        [Test]
        public void Print_help_test()
        {
            var arguments = new[] { "help" };
            var result = Program.Main(arguments);
            Assert.That(result, Is.EqualTo(0));
        }

        /// <summary>
        /// Test command line help topics
        /// </summary>
        [Test]
        public void Print_help_topic_test()
        {
            var arguments = new[] { "help=infile" };
            var result = Program.Main(arguments);
            Assert.That(result, Is.EqualTo(0));
            arguments = ["help=outpath"];
            result = Program.Main(arguments);
            Assert.That(result, Is.EqualTo(0));
            arguments = ["help=outname"];
            result = Program.Main(arguments);
            Assert.That(result, Is.EqualTo(0));
            arguments = ["help=cpucount"];
            result = Program.Main(arguments);
            Assert.That(result, Is.EqualTo(0));
            arguments = ["help=paramsweep"];
            result = Program.Main(arguments);
            Assert.That(result, Is.EqualTo(0));
            arguments = ["help=paramsweepdelta"];
            result = Program.Main(arguments);
            Assert.That(result, Is.EqualTo(0));
            arguments = ["help=paramsweeplist"];
            result = Program.Main(arguments);
            Assert.That(result, Is.EqualTo(0));
            arguments = ["help=invalid"];
            result = Program.Main(arguments);
            Assert.That(result, Is.EqualTo(0));
        }

        /// <summary>
        /// Test version number
        /// </summary>
        [Test]
        public void Test_version_number()
        {
            var version = Program.GetVersionNumber();
            var levels = version.Split('.').Length;
            Assert.That(levels, Is.EqualTo(4));
            version = Program.GetVersionNumber(1);
            levels = version.Split('.').Length;
            Assert.That(levels, Is.EqualTo(1));
            version = Program.GetVersionNumber(2);
            levels = version.Split('.').Length;
            Assert.That(levels, Is.EqualTo(2));
            version = Program.GetVersionNumber(3);
            levels = version.Split('.').Length;
            Assert.That(levels, Is.EqualTo(3));
            version = Program.GetVersionNumber(5);
            levels = version.Split('.').Length;
            Assert.That(levels, Is.EqualTo(4));
        }
    }
}
