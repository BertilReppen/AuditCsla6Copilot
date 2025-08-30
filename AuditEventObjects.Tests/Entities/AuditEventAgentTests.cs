using System;
using System.Threading.Tasks;
using NUnit.Framework;
using FluentAssertions;
using Audit.Version5;

namespace AuditEventObjects.Tests.Entities
{
    /// <summary>
    /// Unit tests for the AuditEventAgent entity class
    /// </summary>
    [TestFixture]
    public class AuditEventAgentTests : BaseAuditEventTest
    {
        [Test]
        public void NewAuditEventAgent_ShouldCreateNewInstance()
        {
            // Act
            var agent = AuditEventAgent.NewAuditEventAgent();

            // Assert
            agent.Should().NotBeNull();
            agent.Should().BeOfType<AuditEventAgent>();
            agent.IsNew.Should().BeTrue();
            agent.IsDirty.Should().BeTrue();
        }

        [Test]
        public async Task NewAuditEventAgentAsync_ShouldCreateNewInstance()
        {
            // Act
            var agent = await AuditEventAgent.NewAuditEventAgentAsync();

            // Assert
            agent.Should().NotBeNull();
            agent.Should().BeOfType<AuditEventAgent>();
            agent.IsNew.Should().BeTrue();
            agent.IsDirty.Should().BeTrue();
        }

        [Test]
        public void AuditEventAgent_ShouldInitializeWithDefaults()
        {
            // Act
            var agent = AuditEventAgent.NewAuditEventAgent();

            // Assert
            agent.Apidentifier.Should().Be(0);
            agent.WhoReference.Should().Be(string.Empty);
            agent.WhoResourcetype.Should().Be(string.Empty);
            agent.WhoDisplay.Should().Be(string.Empty);
            agent.TypeSystem.Should().Be(string.Empty);
            agent.RoleSystem.Should().Be(string.Empty);
        }

        [Test]
        public void AuditEventAgent_ShouldSetWhoPropertiesCorrectly()
        {
            // Arrange
            var agent = AuditEventAgent.NewAuditEventAgent();
            var testReference = "Practitioner/123";
            var testResourceType = "Practitioner";
            var testDisplay = "Dr. John Smith";
            var testIdentifierSystem = "http://hospital.org/practitioners";
            var testIdentifierValue = "DOC123";

            // Act
            agent.WhoReference = testReference;
            agent.WhoResourcetype = testResourceType;
            agent.WhoDisplay = testDisplay;
            agent.WhoIdentifiersystem = testIdentifierSystem;
            agent.WhoIdentifiervalue = testIdentifierValue;

            // Assert
            agent.WhoReference.Should().Be(testReference);
            agent.WhoResourcetype.Should().Be(testResourceType);
            agent.WhoDisplay.Should().Be(testDisplay);
            agent.WhoIdentifiersystem.Should().Be(testIdentifierSystem);
            agent.WhoIdentifiervalue.Should().Be(testIdentifierValue);
            agent.IsDirty.Should().BeTrue();
        }

        [Test]
        public void AuditEventAgent_ShouldSetTypePropertiesCorrectly()
        {
            // Arrange
            var agent = AuditEventAgent.NewAuditEventAgent();
            var testSystem = "http://dicom.nema.org/resources/ontology/DCM";
            var testVersion = "1.0";
            var testCode = "110150";
            var testDisplay = "Application";

            // Act
            agent.TypeSystem = testSystem;
            agent.TypeVersion = testVersion;
            agent.TypeCode = testCode;
            agent.TypeDisplay = testDisplay;

            // Assert
            agent.TypeSystem.Should().Be(testSystem);
            agent.TypeVersion.Should().Be(testVersion);
            agent.TypeCode.Should().Be(testCode);
            agent.TypeDisplay.Should().Be(testDisplay);
        }

        [Test]
        public void AuditEventAgent_ShouldSetRolePropertiesCorrectly()
        {
            // Arrange
            var agent = AuditEventAgent.NewAuditEventAgent();
            var testRoleSystem = "http://dicom.nema.org/resources/ontology/DCM";
            var testRoleCode = "110153";
            var testRoleDisplay = "Source Role ID";

            // Act
            agent.RoleSystem = testRoleSystem;
            agent.RoleCode = testRoleCode;
            agent.RoleDisplay = testRoleDisplay;

            // Assert
            agent.RoleSystem.Should().Be(testRoleSystem);
            agent.RoleCode.Should().Be(testRoleCode);
            agent.RoleDisplay.Should().Be(testRoleDisplay);
        }

        [Test]
        public void AuditEventAgent_ShouldHandleOrareferenceCorrectly()
        {
            // Arrange
            var agent = AuditEventAgent.NewAuditEventAgent();
            var testOraReference = 12345L;

            // Act
            agent.WhoOrareference = testOraReference;

            // Assert
            agent.WhoOrareference.Should().Be(testOraReference);
        }

        [Test]
        public void AuditEventAgent_ShouldHandleNullablePropertiesCorrectly()
        {
            // Arrange
            var agent = AuditEventAgent.NewAuditEventAgent();

            // Act
            agent.WhoOrareference = null;
            agent.TypeUserselected = null;
            agent.RoleUserselected = null;

            // Assert
            agent.WhoOrareference.Should().BeNull();
            agent.TypeUserselected.Should().BeNull();
            agent.RoleUserselected.Should().BeNull();
        }

        [Test]
        public void AuditEventAgent_ShouldSetUserSelectedFlags()
        {
            // Arrange
            var agent = AuditEventAgent.NewAuditEventAgent();

            // Act
            agent.TypeUserselected = 1; // true
            agent.RoleUserselected = 0; // false

            // Assert
            agent.TypeUserselected.Should().Be(1);
            agent.RoleUserselected.Should().Be(0);
        }

        [Test]
        public void AuditEventAgent_ShouldBeSerializable()
        {
            // Arrange & Act
            var agent = AuditEventAgent.NewAuditEventAgent();

            // Assert
            agent.GetType().Should().BeDecoratedWith<SerializableAttribute>();
        }

        [Test]
        public void AuditEventAgent_ShouldValidateStringLengths()
        {
            // Arrange
            var agent = AuditEventAgent.NewAuditEventAgent();
            var longString = new string('A', 101);

            // Act & Assert - Should not throw for valid lengths
            Assert.DoesNotThrow(() => agent.WhoReference = longString.Substring(0, 50));
            Assert.DoesNotThrow(() => agent.WhoDisplay = longString.Substring(0, 80));
            Assert.DoesNotThrow(() => agent.TypeSystem = longString.Substring(0, 100));
        }

        [Test]
        public void AuditEventAgent_ShouldSetApidentifier()
        {
            // Arrange
            var agent = AuditEventAgent.NewAuditEventAgent();
            var testApidentifier = 999L;

            // Act
            agent.Apidentifier = testApidentifier;

            // Assert
            agent.Apidentifier.Should().Be(testApidentifier);
        }

        [Test]
        public void AuditEventAgent_CompleteScenario_ShouldWork()
        {
            // Arrange
            var agent = AuditEventAgent.NewAuditEventAgent();

            // Act - Set up a complete healthcare audit agent
            agent.Apidentifier = 123L;
            agent.WhoReference = "Practitioner/DOC123";
            agent.WhoResourcetype = "Practitioner";
            agent.WhoDisplay = "Dr. Sarah Johnson, MD";
            agent.WhoIdentifiersystem = "http://hospital.org/practitioners";
            agent.WhoIdentifiervalue = "DOC123";
            
            // Agent type - Human user
            agent.TypeSystem = "http://dicom.nema.org/resources/ontology/DCM";
            agent.TypeCode = "110150";
            agent.TypeDisplay = "Application";
            agent.TypeUserselected = 1;
            
            // Agent role - Source
            agent.RoleSystem = "http://dicom.nema.org/resources/ontology/DCM";
            agent.RoleCode = "110153";
            agent.RoleDisplay = "Source Role ID";
            agent.RoleUserselected = 1;

            // Assert
            agent.Apidentifier.Should().Be(123L);
            agent.WhoReference.Should().Be("Practitioner/DOC123");
            agent.WhoResourcetype.Should().Be("Practitioner");
            agent.WhoDisplay.Should().Be("Dr. Sarah Johnson, MD");
            agent.TypeCode.Should().Be("110150");
            agent.RoleCode.Should().Be("110153");
            agent.IsDirty.Should().BeTrue();
        }

        [Test]
        public async Task GetByApidentifierAgentId_ShouldNotThrow()
        {
            // Arrange
            var testApidentifier = 1L;
            var testAgentId = 1L;

            // Act & Assert - Should not throw, though result depends on data
            Assert.DoesNotThrowAsync(async () =>
            {
                var agent = await AuditEventAgent.GetByApidentifierAgentIdAsync(testApidentifier, testAgentId);
                // Result depends on actual data availability
            });
        }
    }
}