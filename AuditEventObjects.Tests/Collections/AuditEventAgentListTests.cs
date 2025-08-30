using System;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using FluentAssertions;
using Audit.Version5;

namespace AuditEventObjects.Tests.Collections
{
    /// <summary>
    /// Unit tests for the AuditEventAgentList collection class
    /// </summary>
    [TestFixture]
    public class AuditEventAgentListTests : BaseAuditEventTest
    {
        [Test]
        public void NewList_ShouldCreateEmptyList()
        {
            // Act
            var agentList = AuditEventAgentList.NewList();

            // Assert
            agentList.Should().NotBeNull();
            agentList.Should().BeOfType<AuditEventAgentList>();
            agentList.Count.Should().Be(0);
          //  agentList.IsNew.Should().BeTrue();
            agentList.IsDirty.Should().BeFalse(); // New empty lists are not dirty
        }

        [Test]
        public async Task NewListAsync_ShouldCreateEmptyList()
        {
            // Act
            var agentList = await AuditEventAgentList.NewListAsync();

            // Assert
            agentList.Should().NotBeNull();
            agentList.Should().BeOfType<AuditEventAgentList>();
            agentList.Count.Should().Be(0);
           // agentList.IsNew.Should().BeTrue();
        }

        [Test]
        public void AuditEventAgentList_ShouldAddNewAgent()
        {
            // Arrange
            var agentList = AuditEventAgentList.NewList();

            // Act
            var newAgent = agentList.AddNew();

            // Assert
            agentList.Count.Should().Be(1);
            newAgent.Should().NotBeNull();
            newAgent.Should().BeOfType<AuditEventAgent>();
            newAgent.IsNew.Should().BeTrue();
            agentList.IsDirty.Should().BeTrue(); // List becomes dirty when item added
        }

        [Test]
        public void AuditEventAgentList_ShouldRemoveAgent()
        {
            // Arrange
            var agentList = AuditEventAgentList.NewList();
            var agent = agentList.AddNew();
            agent.Apidentifier = 123L;
            agent.WhoReference = "Practitioner/123";

            // Act
            agentList.Remove(agent);

            // Assert
            agentList.Count.Should().Be(0);
            agentList.IsDirty.Should().BeTrue();
        }

        [Test]
        public void AuditEventAgentList_ShouldFindAgentByKey()
        {
            // Arrange
            var agentList = AuditEventAgentList.NewList();
            var agent1 = agentList.AddNew();
            agent1.Apidentifier = 123L;
            agent1.AgentId = 1L;
            agent1.WhoReference = "Practitioner/123";

            var agent2 = agentList.AddNew();
            agent2.Apidentifier = 123L;
            agent2.AgentId = 2L;
            agent2.WhoReference = "Practitioner/456";

            // Act
            var foundAgent = agentList.GetAuditEventAgent(123L, 2L);
            var containsAgent = agentList.Contains(123L, 2L);

            // Assert
            foundAgent.Should().NotBeNull();
            foundAgent.AgentId.Should().Be(2L);
            foundAgent.WhoReference.Should().Be("Practitioner/456");
            containsAgent.Should().BeTrue();
        }

        [Test]
        public void AuditEventAgentList_ShouldNotFindNonexistentAgent()
        {
            // Arrange
            var agentList = AuditEventAgentList.NewList();
            var agent = agentList.AddNew();
            agent.Apidentifier = 123L;
            agent.AgentId = 1L;

            // Act
            var foundAgent = agentList.GetAuditEventAgent(123L, 999L);
            var containsAgent = agentList.Contains(123L, 999L);

            // Assert
            foundAgent.Should().BeNull();
            containsAgent.Should().BeFalse();
        }

        [Test]
        public void AuditEventAgentList_ShouldBeEnumerable()
        {
            // Arrange
            var agentList = AuditEventAgentList.NewList();
            var agent1 = agentList.AddNew();
            agent1.WhoReference = "Practitioner/123";
            
            var agent2 = agentList.AddNew();
            agent2.WhoReference = "Practitioner/456";

            // Act
            var references = agentList.Select(a => a.WhoReference).ToList();

            // Assert
            references.Should().HaveCount(2);
            references.Should().Contain("Practitioner/123");
            references.Should().Contain("Practitioner/456");
        }

        [Test]
        public void AuditEventAgentList_IsDirty_ShouldReflectChildChanges()
        {
            // Arrange
            var agentList = AuditEventAgentList.NewList();
            var agent = agentList.AddNew();
         //   agentList.AcceptChanges(); // Make list clean
            agentList.IsDirty.Should().BeFalse();

            // Act
            agent.WhoReference = "Changed";

            // Assert
            agentList.IsDirty.Should().BeTrue();
        }

        [Test]
        public void AuditEventAgentList_ShouldBeSerializable()
        {
            // Arrange & Act
            var agentList = AuditEventAgentList.NewList();

            // Assert
            agentList.GetType().Should().BeDecoratedWith<SerializableAttribute>();
        }

        [Test]
        public void AuditEventAgentList_ShouldSupportCompleteHealthcareScenario()
        {
            // Arrange
            var agentList = AuditEventAgentList.NewList();

            // Act - Create multiple agents for a healthcare audit event
            
            // Primary physician
            var physician = agentList.AddNew();
            physician.Apidentifier = 100L;
            physician.AgentId = 1L;
            physician.WhoReference = "Practitioner/DOC123";
            physician.WhoResourcetype = "Practitioner";
            physician.WhoDisplay = "Dr. Sarah Johnson, MD";
            physician.TypeCode = "110150";
            physician.RoleCode = "110153";

            // Nurse
            var nurse = agentList.AddNew();
            nurse.Apidentifier = 100L;
            nurse.AgentId = 2L;
            nurse.WhoReference = "Practitioner/NURSE456";
            nurse.WhoResourcetype = "Practitioner";
            nurse.WhoDisplay = "Jane Smith, RN";
            nurse.TypeCode = "110150";
            nurse.RoleCode = "110154";

            // System application
            var system = agentList.AddNew();
            system.Apidentifier = 100L;
            system.AgentId = 3L;
            system.WhoReference = "Device/EMR-SYSTEM";
            system.WhoResourcetype = "Device";
            system.WhoDisplay = "Hospital EMR System";
            system.TypeCode = "110150";
            system.RoleCode = "110150";

            // Assert
            agentList.Count.Should().Be(3);
            agentList.Should().Contain(a => a.WhoDisplay.Contains("Dr. Sarah Johnson"));
            agentList.Should().Contain(a => a.WhoDisplay.Contains("Jane Smith"));
            agentList.Should().Contain(a => a.WhoDisplay.Contains("EMR System"));
            agentList.IsDirty.Should().BeTrue();
        }

        [Test]
        public async Task GetByApidentifier_ShouldNotThrow()
        {
            // Arrange
            var testApidentifier = 1L;

            // Act & Assert - Should not throw, though result depends on data
            Assert.DoesNotThrowAsync(async () =>
            {
                var agentList = await AuditEventAgentList.GetByApidentifierAsync(testApidentifier);
                // Result depends on actual data availability
            });
        }

        [Test]
        public async Task GetAll_ShouldNotThrow()
        {
            // Act & Assert - Should not throw, though result depends on data
            Assert.DoesNotThrowAsync(async () =>
            {
                var agentList = await AuditEventAgentList.GetAllAsync();
                // Result depends on actual data availability
            });
        }

        [Test]
        public async Task CountWithCriteria_ShouldNotThrow()
        {
            // Arrange
            var criteria = new AuditEventCriteria();
            criteria.Apidentifier = 1L;

            // Act & Assert - Should not throw
            Assert.DoesNotThrowAsync(async () =>
            {
                var agentList = AuditEventAgentList.NewList();
                var count = await agentList.CountWithCriteriaAsync(criteria);
                // Result depends on actual data
            });
        }

        [Test]
        public void AuditEventAgentList_ShouldHandleIndexAccess()
        {
            // Arrange
            var agentList = AuditEventAgentList.NewList();
            var agent1 = agentList.AddNew();
            agent1.WhoDisplay = "First Agent";
            
            var agent2 = agentList.AddNew();
            agent2.WhoDisplay = "Second Agent";

            // Act & Assert
            agentList[0].WhoDisplay.Should().Be("First Agent");
            agentList[1].WhoDisplay.Should().Be("Second Agent");
            agentList.Count.Should().Be(2);
        }

        [Test]
        public void AuditEventAgentList_ShouldSupportClearOperation()
        {
            // Arrange
            var agentList = AuditEventAgentList.NewList();
            agentList.AddNew();
            agentList.AddNew();
            agentList.Count.Should().Be(2);

            // Act
            agentList.Clear();

            // Assert
            agentList.Count.Should().Be(0);
            agentList.IsDirty.Should().BeTrue();
        }
    }
}