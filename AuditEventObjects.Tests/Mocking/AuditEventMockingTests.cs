using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NUnit.Framework;
using FluentAssertions;
using Csla;
using Audit.Version5;
using Audit.Version5.Services;

namespace AuditEventObjects.Tests.Mocking
{
    /// <summary>
    /// Tests that demonstrate how to use mocking with AuditEventObjects for isolated unit testing
    /// </summary>
    [TestFixture]
    public class AuditEventMockingTests : BaseAuditEventTest
    {
        private Mock<IAuditEventDataService> _mockAuditEventService;
        private Mock<IAuditEventAgentListDataService> _mockAgentListService;
        private Mock<IAuditEventEntityListDataService> _mockEntityListService;

        protected override void ConfigureTestServices(IServiceCollection services)
        {
            base.ConfigureTestServices(services);

            // Create mocks
            _mockAuditEventService = new Mock<IAuditEventDataService>();
            _mockAgentListService = new Mock<IAuditEventAgentListDataService>();
            _mockEntityListService = new Mock<IAuditEventEntityListDataService>();

            // Replace real services with mocks
            services.AddSingleton(_mockAuditEventService.Object);
            services.AddSingleton(_mockAgentListService.Object);
            services.AddSingleton(_mockEntityListService.Object);
        }

        [Test]
        public void Mock_AuditEventService_ShouldReturnMockedData()
        {
            // Arrange
            var expectedAuditEvent = AuditEvent.NewAuditEvent();
            expectedAuditEvent.Apidentifier = 123L;
            expectedAuditEvent.TypeCode = "110112";
            
            _mockAuditEventService
                .Setup(s => s.GetByApidentifier(It.IsAny<long>()))
                .Returns(expectedAuditEvent);

            // Act
            var result = _mockAuditEventService.Object.GetByApidentifier(123L);

            // Assert
            result.Should().NotBeNull();
            result.Apidentifier.Should().Be(123L);
            result.TypeCode.Should().Be("110112");
            _mockAuditEventService.Verify(s => s.GetByApidentifier(123L), Times.Once);
        }

        [Test]
        public async Task Mock_AuditEventService_Async_ShouldReturnMockedData()
        {
            // Arrange
            var expectedAuditEvent = AuditEvent.NewAuditEvent();
            expectedAuditEvent.Apidentifier = 456L;
            expectedAuditEvent.ActionCode = "R";
            
            _mockAuditEventService
                .Setup(s => s.GetByApidentifierAsync(It.IsAny<long>()))
                .ReturnsAsync(expectedAuditEvent);

            // Act
            var result = await _mockAuditEventService.Object.GetByApidentifierAsync(456L);

            // Assert
            result.Should().NotBeNull();
            result.Apidentifier.Should().Be(456L);
            result.ActionCode.Should().Be("R");
            _mockAuditEventService.Verify(s => s.GetByApidentifierAsync(456L), Times.Once);
        }

        [Test]
        public void Mock_AgentListService_ShouldReturnMockedList()
        {
            // Arrange
            var mockAgentList = AuditEventAgentList.NewList();
            var agent = mockAgentList.AddNew();
            agent.Apidentifier = 100L;
            agent.WhoReference = "Practitioner/MOCK123";
            agent.WhoDisplay = "Dr. Mock Physician";

            _mockAgentListService
                .Setup(s => s.GetByApidentifier(It.IsAny<long>()))
                .Returns(mockAgentList);

            // Act
            var result = _mockAgentListService.Object.GetByApidentifier(100L);

            // Assert
            result.Should().NotBeNull();
            result.Count.Should().Be(1);
            result[0].WhoReference.Should().Be("Practitioner/MOCK123");
            result[0].WhoDisplay.Should().Be("Dr. Mock Physician");
            _mockAgentListService.Verify(s => s.GetByApidentifier(100L), Times.Once);
        }

        [Test]
        public void Mock_EntityListService_ShouldReturnMockedList()
        {
            // Arrange
            var mockEntityList = AuditEventEntityList.NewList();
            var entity = mockEntityList.AddNew();
            entity.Apidentifier = 200L;
            entity.WhatReference = "Patient/MOCK456";
            entity.WhatDisplay = "Mock Patient Data";

            _mockEntityListService
                .Setup(s => s.GetByApidentifier(It.IsAny<long>()))
                .Returns(mockEntityList);

            // Act
            var result = _mockEntityListService.Object.GetByApidentifier(200L);

            // Assert
            result.Should().NotBeNull();
            result.Count.Should().Be(1);
            result[0].WhatReference.Should().Be("Patient/MOCK456");
            result[0].WhatDisplay.Should().Be("Mock Patient Data");
            _mockEntityListService.Verify(s => s.GetByApidentifier(200L), Times.Once);
        }

        [Test]
        public void Mock_ServiceWithException_ShouldThrowExpectedException()
        {
            // Arrange
            _mockAuditEventService
                .Setup(s => s.GetByApidentifier(It.IsAny<long>()))
                .Throws(new InvalidOperationException("Mock exception"));

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => 
                _mockAuditEventService.Object.GetByApidentifier(999L));
            
            _mockAuditEventService.Verify(s => s.GetByApidentifier(999L), Times.Once);
        }

        [Test]
        public void Mock_ServiceWithCallback_ShouldExecuteCallback()
        {
            // Arrange
            var callbackExecuted = false;
            var expectedAuditEvent = AuditEvent.NewAuditEvent();
            
            _mockAuditEventService
                .Setup(s => s.CreateNew())
                .Returns(expectedAuditEvent)
                .Callback(() => callbackExecuted = true);

            // Act
            var result = _mockAuditEventService.Object.CreateNew();

            // Assert
            result.Should().NotBeNull();
            callbackExecuted.Should().BeTrue();
            _mockAuditEventService.Verify(s => s.CreateNew(), Times.Once);
        }

        [Test]
        public void Mock_ServiceWithParameterValidation_ShouldValidateParameters()
        {
            // Arrange
            var expectedAuditEvent = AuditEvent.NewAuditEvent();
            
            _mockAuditEventService
                .Setup(s => s.GetByApidentifier(It.Is<long>(id => id > 0)))
                .Returns(expectedAuditEvent);

            // Act & Assert
            var result = _mockAuditEventService.Object.GetByApidentifier(123L);
            result.Should().NotBeNull();

            // This should not match the setup (id <= 0)
            var nullResult = _mockAuditEventService.Object.GetByApidentifier(0L);
            nullResult.Should().BeNull();
        }

        [Test]
        public async Task Mock_CompleteWorkflow_ShouldWork()
        {
            // Arrange - Mock a complete healthcare audit workflow
            var mockAuditEvent = AuditEvent.NewAuditEvent();
            mockAuditEvent.Apidentifier = 300L;
            mockAuditEvent.TypeCode = "110112";
            mockAuditEvent.ActionCode = "R";

            var mockAgentList = AuditEventAgentList.NewList();
            var agent = mockAgentList.AddNew();
            agent.Apidentifier = 300L;
            agent.WhoReference = "Practitioner/DOC789";

            var mockEntityList = AuditEventEntityList.NewList();
            var entity = mockEntityList.AddNew();
            entity.Apidentifier = 300L;
            entity.WhatReference = "Patient/PAT789";

            // Setup mocks
            _mockAuditEventService
                .Setup(s => s.CreateNewAsync())
                .ReturnsAsync(mockAuditEvent);

            _mockAgentListService
                .Setup(s => s.GetByApidentifierAsync(300L))
                .ReturnsAsync(mockAgentList);

            _mockEntityListService
                .Setup(s => s.GetByApidentifierAsync(300L))
                .ReturnsAsync(mockEntityList);

            // Act
            var auditEvent = await _mockAuditEventService.Object.CreateNewAsync();
            var agents = await _mockAgentListService.Object.GetByApidentifierAsync(300L);
            var entities = await _mockEntityListService.Object.GetByApidentifierAsync(300L);

            // Assert
            auditEvent.Should().NotBeNull();
            auditEvent.TypeCode.Should().Be("110112");
            
            agents.Should().NotBeNull();
            agents.Count.Should().Be(1);
            agents[0].WhoReference.Should().Be("Practitioner/DOC789");
            
            entities.Should().NotBeNull();
            entities.Count.Should().Be(1);
            entities[0].WhatReference.Should().Be("Patient/PAT789");

            // Verify all service calls
            _mockAuditEventService.Verify(s => s.CreateNewAsync(), Times.Once);
            _mockAgentListService.Verify(s => s.GetByApidentifierAsync(300L), Times.Once);
            _mockEntityListService.Verify(s => s.GetByApidentifierAsync(300L), Times.Once);
        }

        [Test]
        public void Mock_ServiceWithMultipleSetups_ShouldReturnCorrectResults()
        {
            // Arrange - Setup different responses for different inputs
            var auditEvent1 = AuditEvent.NewAuditEvent();
            auditEvent1.Apidentifier = 1L;
            auditEvent1.TypeCode = "TYPE1";

            var auditEvent2 = AuditEvent.NewAuditEvent();
            auditEvent2.Apidentifier = 2L;
            auditEvent2.TypeCode = "TYPE2";

            _mockAuditEventService
                .Setup(s => s.GetByApidentifier(1L))
                .Returns(auditEvent1);

            _mockAuditEventService
                .Setup(s => s.GetByApidentifier(2L))
                .Returns(auditEvent2);

            // Act
            var result1 = _mockAuditEventService.Object.GetByApidentifier(1L);
            var result2 = _mockAuditEventService.Object.GetByApidentifier(2L);

            // Assert
            result1.Apidentifier.Should().Be(1L);
            result1.TypeCode.Should().Be("TYPE1");
            
            result2.Apidentifier.Should().Be(2L);
            result2.TypeCode.Should().Be("TYPE2");
        }

        [Test]
        public void Mock_ServiceCalls_ShouldBeVerifiable()
        {
            // Arrange
            _mockAuditEventService
                .Setup(s => s.Exists(It.IsAny<AuditEventCriteria>()))
                .Returns(true);

            var criteria = new AuditEventCriteria { Apidentifier = 123L };

            // Act
            var exists = _mockAuditEventService.Object.Exists(criteria);

            // Assert
            exists.Should().BeTrue();
            
            // Verify the method was called with specific criteria
            _mockAuditEventService.Verify(
                s => s.Exists(It.Is<AuditEventCriteria>(c => c.Apidentifier == 123L)), 
                Times.Once);
        }
    }
}