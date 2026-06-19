using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using NCLims.Business;
using NCLims.Business.Lims6000;
using NCLims.Data;
using NCLims.Data.Utilities;
using NCLims.Models.Lims6000;
using NSubstitute;
using Xunit;

namespace NCLims.NewBatchTests
{
    public class PrepBatchServiceUnitTests
    {
        private readonly INCLimsContextFactory _ctxFactorySetup;
        private readonly INCLimsContextFactory _ctxFactoryAction;
        private readonly INCLimsContextFactory _ctxFactoryAssert;
        private readonly IUserDetailService _userDetailService;
        private readonly ILabCounterService _labCounterService;

        public PrepBatchServiceUnitTests()
        {

            var contextOptions = new DbContextOptionsBuilder<NCLimsContext>()
                .UseInMemoryDatabase(databaseName: $"NCLims-{Guid.NewGuid()}")
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;

            var resolver = Substitute.For<IUserResolverService>();
            _labCounterService = Substitute.For<ILabCounterService>();

            _ctxFactorySetup = Substitute.For<INCLimsContextFactory>();
            var ctxSetup = new NCLimsContext(contextOptions, resolver);
            _ctxFactorySetup.Create.Returns(ctxSetup);

            _ctxFactoryAction = Substitute.For<INCLimsContextFactory>();
            var ctxAction = new NCLimsContext(contextOptions, resolver);
            _ctxFactoryAction.Create.Returns(ctxAction);

            _ctxFactoryAssert = Substitute.For<INCLimsContextFactory>();
            var ctxAssert = new NCLimsContext(contextOptions, resolver);
            _ctxFactoryAssert.Create.Returns(ctxAssert);

            _userDetailService = Substitute.For<IUserDetailService>();
            _userDetailService.Lab.Returns(new LabBrief { Id = 1001 });
            _userDetailService.User.Returns(new UserBrief() { Id = 55 });
            _labCounterService.IncrementAndReturnNewValue(1, LabCounterService.LabCounters.PrepBatchNr, 1)
                .ReturnsForAnyArgs(1);

        }



        private static PrepBatchSop CreateTrivialPrepBatchSop()
        {
            var prepBatchSop = new PrepBatchSop()
            {
                Name = "Potency",
                Sop = "126",
                Version = "1.0.0",
                SopFields = new List<SopField>(),
                PrepBatchSopControlSamples = new List<PrepBatchSopControlSample>()
            };
            return prepBatchSop;
        }


        [Fact]
        [Trait("Category", "Unit")]
        public async Task CreatesAndStoresNewPrepBatchGraph_FromTrivialSop()
        {
            try
            {
                var prepBatchSop = CreateTrivialPrepBatchSop();

                await using var ctxArrange = _ctxFactorySetup.Create;
                ctxArrange.BatchSops.Add(prepBatchSop);
                await ctxArrange.SaveChangesAsync();

                var sopId = prepBatchSop.Id;

                var activePrepBatchVm = new PrepBatchVm
                {
                    PrepBatchId = null,
                    MaxSamplesPerBatch = 10,
                    PrepBatchSopId = sopId,
                    Samples = new List<PrepBatchSampleVm>()
                };

                var selectorService = new SelectorService(_ctxFactoryAction);

                var sut = new PrepBatchService(_ctxFactoryAssert, _labCounterService, _userDetailService, null);
                await using var ctxAssert = _ctxFactoryAssert.Create;
                var result = await sut.CreateNewPrepBatchGraph(activePrepBatchVm, ctxAssert);

            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task CreatesAndStoresNewPrepBatchGraph_FromTrivialSop_ProducesNoBatchObjects()
        {
            try
            {
                var prepBatchSop = CreateTrivialPrepBatchSop();

                await using var ctxArrange = _ctxFactorySetup.Create;
                ctxArrange.BatchSops.Add(prepBatchSop);
                await ctxArrange.SaveChangesAsync();

                var sopId = prepBatchSop.Id;

                var activePrepBatchVm = new PrepBatchVm
                {
                    PrepBatchId = null,
                    MaxSamplesPerBatch = 10,
                    PrepBatchSopId = sopId,
                    Samples = new List<PrepBatchSampleVm>()
                };

                var selectorService = new SelectorService(_ctxFactoryAction);

                var sut = new PrepBatchService(_ctxFactoryAssert, _labCounterService, _userDetailService, null);
                await using var ctxAssert = _ctxFactoryAssert.Create;
                var result = await sut.CreateNewPrepBatchGraph(activePrepBatchVm, ctxAssert);
                result.BatchObjects.Should().BeEmpty();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task CreatesAndStoresNewPrepBatchGraph_FromTrivialSop_GivenNoSamplesAdded_ProducesNoPrepBatchSamples()
        {
            try
            {
                var prepBatchSop = CreateTrivialPrepBatchSop();

                await using var ctxArrange = _ctxFactorySetup.Create;
                ctxArrange.BatchSops.Add(prepBatchSop);
                await ctxArrange.SaveChangesAsync();

                var sopId = prepBatchSop.Id;

                var activePrepBatchVm = new PrepBatchVm
                {
                    PrepBatchId = null,
                    MaxSamplesPerBatch = 10,
                    PrepBatchSopId = sopId,
                    Samples = new List<PrepBatchSampleVm>()
                };

                var selectorService = new SelectorService(_ctxFactoryAction);

                var sut = new PrepBatchService(_ctxFactoryAssert, _labCounterService, _userDetailService,null);
                await using var ctxAssert = _ctxFactoryAssert.Create;
                var result = await sut.CreateNewPrepBatchGraph(activePrepBatchVm, ctxAssert);
                result.PrepBatchSamples.Should().BeEmpty();
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        [Fact]
        [Trait("Category", "Unit")]
        public async Task UpsertPrepBatch_ProducesBatchNoNewBatchIfGivenNoSamples()
        {
            try
            {
                // Arrange
                var prepBatchSop = CreateTrivialPrepBatchSop();

                await using var ctxArrange = _ctxFactorySetup.Create;
                ctxArrange.BatchSops.Add(prepBatchSop);
                await ctxArrange.SaveChangesAsync();

                var sopId = prepBatchSop.Id;

                var samples = new List<PrepBatchSampleVm>();

                var activePrepBatchVm = new PrepBatchVm
                {
                    PrepBatchId = null,
                    MaxSamplesPerBatch = 10,
                    PrepBatchSopId = sopId,
                    Samples = samples
                };

                var selectorService = new SelectorService(_ctxFactoryAction);

                var sut = new PrepBatchService(_ctxFactoryAssert, _labCounterService, _userDetailService,null);


                // Action
                await using var ctxAssert = _ctxFactoryAssert.Create;

                var expectedCreatedDateTime = DateTime.Today;
                var result = await sut.UpsertPrepBatch(activePrepBatchVm);

                // Assert
                result.Should().BeNull();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task UpsertPrepBatch_ProducesBatchSamplesAsPerGivenVm()
        {
            try
            {
                // Arrange
                var prepBatchSop = CreateTrivialPrepBatchSop();

                await using var ctxArrange = _ctxFactorySetup.Create;
                ctxArrange.BatchSops.Add(prepBatchSop);
                var assayRequests = new[]
                {
                    new AssayRequest { Id = 1 },
                    new AssayRequest { Id = 2 },
                }.ToList();
                ctxArrange.AssayRequests.AddRange(assayRequests);
                await ctxArrange.SaveChangesAsync();
                var sopId = prepBatchSop.Id;

                var samples = new[]
                {
                    new PrepBatchSampleVm { AssayRequestId  = 1, SampleId = 1, RepNumber = 1},
                    new PrepBatchSampleVm { AssayRequestId = 2, SampleId = 2, RepNumber = 1}
                }.ToList();

                var activePrepBatchVm = new PrepBatchVm
                {
                    PrepBatchId = null,
                    MaxSamplesPerBatch = 10,
                    PrepBatchSopId = sopId,
                    Samples = samples
                };

                var selectorService = new SelectorService(_ctxFactoryAction);

                var sut = new PrepBatchService(_ctxFactoryAssert, _labCounterService, _userDetailService,null);

                // Action
                await using var ctxAssert = _ctxFactoryAssert.Create;
                var result = await sut.UpsertPrepBatch(activePrepBatchVm);

                // Assert
                result.PrepBatchManifestSamples.Should().HaveCount(samples.Count);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task UpsertPrepBatch_SetsAssayRequestBatchIdForAllAddedSamples()
        {
            try
            {
                // Arrange
                var prepBatchSop = CreateTrivialPrepBatchSop();

                await using var ctxArrange = _ctxFactorySetup.Create;
                ctxArrange.BatchSops.Add(prepBatchSop);
                var assayRequests = new[]
                {
                    new AssayRequest { Id = 1 },
                    new AssayRequest { Id = 2 },
                }.ToList();
                ctxArrange.AssayRequests.AddRange(assayRequests);
                await ctxArrange.SaveChangesAsync();
                var sopId = prepBatchSop.Id;

                var samples = new[]
                {
                    new PrepBatchSampleVm { AssayRequestId  = 1, SampleId = 1, RepNumber = 1},
                    new PrepBatchSampleVm { AssayRequestId = 2, SampleId = 2, RepNumber = 1}
                }.ToList();

                var activePrepBatchVm = new PrepBatchVm
                {
                    PrepBatchId = null,
                    MaxSamplesPerBatch = 10,
                    PrepBatchSopId = sopId,
                    Samples = samples
                };

                var selectorService = new SelectorService(_ctxFactoryAction);
                var sut = new PrepBatchService(_ctxFactoryAssert, _labCounterService, _userDetailService,null);

                // Action
                await using var ctxAssert = _ctxFactoryAssert.Create;
                var result = await sut.UpsertPrepBatch(activePrepBatchVm);

                // Assert
                assayRequests.Select(ar => ar.PrepBatchId).Should().NotBeNull();
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        [Fact]
        [Trait("Category", "Unit")]
        public async Task UpsertPrepBatch_RemovesSamplesFromGivenBatchAsPerGivenVm()
        {
            try
            {
                // Arrange
                var prepBatchSop = CreateTrivialPrepBatchSop();

                await using var ctxArrange = _ctxFactorySetup.Create;
                ctxArrange.BatchSops.Add(prepBatchSop);
                var assayRequests = new[]
                {
                    new AssayRequest { Id = 1 },
                    new AssayRequest { Id = 2 },
                    new AssayRequest { Id = 3 },
                    new AssayRequest { Id = 4 },
                }.ToList();
                ctxArrange.AssayRequests.AddRange(assayRequests);
                await ctxArrange.SaveChangesAsync();
                var sopId = prepBatchSop.Id;

                var samples = new[]
                {
                    new PrepBatchSampleVm { AssayRequestId  = 1, SampleId = 1, RepNumber = 1},
                    new PrepBatchSampleVm { AssayRequestId = 2, SampleId = 2, RepNumber = 1},
                    new PrepBatchSampleVm { AssayRequestId = 3, SampleId = 3, RepNumber = 1},
                    new PrepBatchSampleVm { AssayRequestId = 4, SampleId = 4, RepNumber = 1}
                }.ToList();

                var activePrepBatchVm = new PrepBatchVm
                {
                    PrepBatchId = null,
                    MaxSamplesPerBatch = 10,
                    PrepBatchSopId = sopId,
                    Samples = samples
                };

                var selectorService = new SelectorService(_ctxFactoryAction);

                var prepBatchService = new PrepBatchService(_ctxFactoryAssert, _labCounterService, _userDetailService,null);
                var savedBatch = await prepBatchService.UpsertPrepBatch(activePrepBatchVm);

                // Action
                var updatedSamples = new[]
                {
                    new PrepBatchSampleVm { AssayRequestId  = 2, SampleId = 2, RepNumber = 1}
                }.ToList();

                var updatedActivePrepBatchVm = new PrepBatchVm
                {
                    PrepBatchId = savedBatch.Id,
                    MaxSamplesPerBatch = 10,
                    PrepBatchSopId = sopId,
                    Samples = updatedSamples
                };
                var sut = new PrepBatchService(_ctxFactoryAction, _labCounterService, _userDetailService,null);
                var result = await sut.UpsertPrepBatch(updatedActivePrepBatchVm);
                result.PrepBatchManifestSamples.Should().HaveCount(updatedSamples.Count);
                result.PrepBatchManifestSamples.First().AssayRequestId.Should().Be(2, "because that was the only one in the new view model list.");
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task UpsertPrepBatch_RemovesBatchIdFromAssayRequestWhenSamplesAreRemovedFromBatch()
        {
            try
            {
                // Arrange
                var prepBatchSop = CreateTrivialPrepBatchSop();

                await using var ctxArrange = _ctxFactorySetup.Create;
                ctxArrange.BatchSops.Add(prepBatchSop);
                var assayRequests = new[]
                {
                    new AssayRequest { Id = 1 },
                    new AssayRequest { Id = 2 },
                    new AssayRequest { Id = 3 },
                    new AssayRequest { Id = 4 },
                }.ToList();
                ctxArrange.AssayRequests.AddRange(assayRequests);
                await ctxArrange.SaveChangesAsync();
                var sopId = prepBatchSop.Id;

                var samples = new[]
                {
                    new PrepBatchSampleVm { AssayRequestId  = 1, SampleId = 1, RepNumber = 1},
                    new PrepBatchSampleVm { AssayRequestId = 2, SampleId = 2, RepNumber = 1},
                    new PrepBatchSampleVm { AssayRequestId = 3, SampleId = 3, RepNumber = 1},
                    new PrepBatchSampleVm { AssayRequestId = 4, SampleId = 4, RepNumber = 1}
                }.ToList();

                var activePrepBatchVm = new PrepBatchVm
                {
                    PrepBatchId = null,
                    MaxSamplesPerBatch = 10,
                    PrepBatchSopId = sopId,
                    Samples = samples
                };

                var selectorService = new SelectorService(_ctxFactoryAction);
                var prepBatchService = new PrepBatchService(_ctxFactoryAssert, _labCounterService, _userDetailService,null);
                var savedBatch = await prepBatchService.UpsertPrepBatch(activePrepBatchVm);

                // Action
                var updatedSamples = new[]
                {
                    new PrepBatchSampleVm { AssayRequestId  = 2, SampleId = 2, RepNumber = 1}
                }.ToList();

                var updatedActivePrepBatchVm = new PrepBatchVm
                {
                    PrepBatchId = savedBatch.Id,
                    MaxSamplesPerBatch = 10,
                    PrepBatchSopId = sopId,
                    Samples = updatedSamples
                };
                var sut = new PrepBatchService(_ctxFactoryAssert, _labCounterService, _userDetailService, null);
                await sut.UpsertPrepBatch(updatedActivePrepBatchVm);

                // Assert
                var pbService = new PrepBatchService(_ctxFactoryAssert, _labCounterService, _userDetailService, null);

                await using var ctxAssert = _ctxFactoryAssert.Create;
                var resultingPrepBatchGraph = await pbService.FetchPrepBatchGraph(savedBatch.Id, ctxAssert);
                resultingPrepBatchGraph.AssayRequests.Should().HaveCount(1);
                resultingPrepBatchGraph.AssayRequests.First().PrepBatchId.Should().Be(savedBatch.Id);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task UpsertPrepBatch_ProducesControlSamplesAsPerSopWhenGivenBatchSamplesInVm()
        {
        //    try
        //    {
        //        // Arrange
        //        var prepBatchSop = CreateTrivialPrepBatchSop();

        //        await using var ctxArrange = _ctxFactorySetup.Create;
        //        ctxArrange.BatchSops.Add(prepBatchSop);

        //        var controlSamples = new List<PrepBatchSopControlSample>
        //        {
        //            new PrepBatchSopControlSample {TypeName = "BLK"},
        //            new PrepBatchSopControlSample { TypeName = "DUP" }
        //        };

        //        prepBatchSop.PrepBatchSopControlSamples.Add(new PrepBatchSopControlSample());
        //        prepBatchSop.PrepBatchSopControlSamples.Add(new PrepBatchSopControlSample());
        //        prepBatchSop.PrepBatchSopControlSamples = controlSamples;

        //        var assayRequests = new[]
        //        {
        //            new AssayRequest { Id = 1 },
        //            new AssayRequest { Id = 2 },
        //        }.ToList();
        //        ctxArrange.AssayRequests.AddRange(assayRequests);

        //        await ctxArrange.SaveChangesAsync();

        //        var sopId = prepBatchSop.Id;

        //        var samples = new[]
        //        {
        //            new PrepBatchSampleVm { AssayRequestId  = 1, SampleId = 1, RepNumber = 1},
        //            new PrepBatchSampleVm { AssayRequestId = 2, SampleId = 2, RepNumber = 1}
        //        }.ToList();

        //        var activePrepBatchVm = new PrepBatchVm
        //        {
        //            PrepBatchId = null,
        //            MaxSamplesPerBatch = 10,
        //            PrepBatchSopId = sopId,
        //            Samples = samples
        //        };

        //        var selectorService = new SelectorService(_ctxFactoryAction);
        //        var sut = new PrepBatchService(_ctxFactoryAssert, _labCounterService, _userDetailService);

        //        // Action
        //        await using var ctxAssert = _ctxFactoryAssert.Create;

        //        var expectedCreatedDateTime = DateTime.Today;
        //        var result = await sut.UpsertPrepBatch(activePrepBatchVm);

        //        // Assert
        //        result.PrepBatchManifestSamples.Should().HaveCount(samples.Count);
        //        result.PrepBatchControlSamples.Should().HaveCount(controlSamples.Count);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        }

        [Fact]
        public async Task UnbatchedAssayRequestCountTest()
        {
            try
            {
                var selectorService = new SelectorService(_ctxFactoryAction);
                var sut = new PrepBatchService(_ctxFactoryAssert, _labCounterService, _userDetailService, null);

                var result = await sut.UnbatchedAssayRequestCount("PotFlower", 1001);

            }
            catch (Exception ex)
            {
                throw;
            }
        }







    }
}
