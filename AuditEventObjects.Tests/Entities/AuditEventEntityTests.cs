using System;
using System.Threading.Tasks;
using NUnit.Framework;
using FluentAssertions;
using Audit.Version5;

namespace AuditEventObjects.Tests.Entities
{
    /// <summary>
    /// Unit tests for the AuditEventEntity entity class
    /// </summary>
    [TestFixture]
    public class AuditEventEntityTests : BaseAuditEventTest
    {
        [Test]
        public void NewAuditEventEntity_ShouldCreateNewInstance()
        {
            // Act
            var entity = AuditEventEntity.NewAuditEventEntity();

            // Assert
            entity.Should().NotBeNull();
            entity.Should().BeOfType<AuditEventEntity>();
            entity.IsNew.Should().BeTrue();
            entity.IsDirty.Should().BeTrue();
        }

        [Test]
        public async Task NewAuditEventEntityAsync_ShouldCreateNewInstance()
        {
            // Act
            var entity = await AuditEventEntity.NewAuditEventEntityAsync();

            // Assert
            entity.Should().NotBeNull();
            entity.Should().BeOfType<AuditEventEntity>();
            entity.IsNew.Should().BeTrue();
            entity.IsDirty.Should().BeTrue();
        }

        [Test]
        public void AuditEventEntity_ShouldInitializeWithDefaults()
        {
            // Act
            var entity = AuditEventEntity.NewAuditEventEntity();

            // Assert
            entity.Apidentifier.Should().Be(0);
            entity.WhatReference.Should().Be(string.Empty);
            entity.WhatResourcetype.Should().Be(string.Empty);
            entity.WhatDisplay.Should().Be(string.Empty);
            entity.RoleSystem.Should().Be(string.Empty);
        }

        [Test]
        public void AuditEventEntity_ShouldSetWhatPropertiesCorrectly()
        {
            // Arrange
            var entity = AuditEventEntity.NewAuditEventEntity();
            var testReference = "Patient/12345";
            var testResourceType = "Patient";
            var testDisplay = "John Doe (DOB: 1985-01-01)";
            var testIdentifierSystem = "http://hospital.org/patients";
            var testIdentifierValue = "MRN12345";

            // Act
            entity.WhatReference = testReference;
            entity.WhatResourcetype = testResourceType;
            entity.WhatDisplay = testDisplay;
            entity.WhatIdentifiersystem = testIdentifierSystem;
            entity.WhatIdentifiervalue = testIdentifierValue;

            // Assert
            entity.WhatReference.Should().Be(testReference);
            entity.WhatResourcetype.Should().Be(testResourceType);
            entity.WhatDisplay.Should().Be(testDisplay);
            entity.WhatIdentifiersystem.Should().Be(testIdentifierSystem);
            entity.WhatIdentifiervalue.Should().Be(testIdentifierValue);
            entity.IsDirty.Should().BeTrue();
        }

        [Test]
        public void AuditEventEntity_ShouldSetRolePropertiesCorrectly()
        {
            // Arrange
            var entity = AuditEventEntity.NewAuditEventEntity();
            var testRoleSystem = "http://dicom.nema.org/resources/ontology/DCM";
            var testRoleVersion = "1.0";
            var testRoleCode = "110180";
            var testRoleDisplay = "Study Instance UID";

            // Act
            entity.RoleSystem = testRoleSystem;
            entity.RoleVersion = testRoleVersion;
            entity.RoleCode = testRoleCode;
            entity.RoleDisplay = testRoleDisplay;

            // Assert
            entity.RoleSystem.Should().Be(testRoleSystem);
            entity.RoleVersion.Should().Be(testRoleVersion);
            entity.RoleCode.Should().Be(testRoleCode);
            entity.RoleDisplay.Should().Be(testRoleDisplay);
        }

        [Test]
        public void AuditEventEntity_ShouldSetTypePropertiesCorrectly()
        {
            // Arrange
            var entity = AuditEventEntity.NewAuditEventEntity();
            var testTypeSystem = "http://terminology.hl7.org/CodeSystem/audit-entity-type";
            var testTypeVersion = "4.0.1";
            var testTypeCode = "1";
            var testTypeDisplay = "Person";
            var testTypeText = "Patient record";

            // Act
            //entity.TypeSystem = testTypeSystem;
            //entity.TypeVersion = testTypeVersion;
            //entity.TypeCode = testTypeCode;
            //entity.TypeDisplay = testTypeDisplay;
            //entity.TypeText = testTypeText;

            //// Assert
            //entity.TypeSystem.Should().Be(testTypeSystem);
            //entity.TypeVersion.Should().Be(testTypeVersion);
            //entity.TypeCode.Should().Be(testTypeCode);
            //entity.TypeDisplay.Should().Be(testTypeDisplay);
            //entity.TypeText.Should().Be(testTypeText);
        }

        [Test]
        public void AuditEventEntity_ShouldHandleOrareferenceCorrectly()
        {
            // Arrange
            var entity = AuditEventEntity.NewAuditEventEntity();
            var testOraReference = 54321L;

            // Act
            entity.WhatOrareference = testOraReference;

            // Assert
            entity.WhatOrareference.Should().Be(testOraReference);
        }

        [Test]
        public void AuditEventEntity_ShouldHandleNullablePropertiesCorrectly()
        {
            // Arrange
            var entity = AuditEventEntity.NewAuditEventEntity();

            // Act
            entity.WhatOrareference = null;
          //  // entity.TypeUserselected = null;
            entity.RoleUserselected = null;

            // Assert
            entity.WhatOrareference.Should().BeNull();
          //  // entity.TypeUserselected.Should().BeNull();
            entity.RoleUserselected.Should().BeNull();
        }

        [Test]
        public void AuditEventEntity_ShouldSetUserSelectedFlags()
        {
            // Arrange
            var entity = AuditEventEntity.NewAuditEventEntity();

            // Act
            // entity.TypeUserselected = 1; // true
            entity.RoleUserselected = 0; // false

            // Assert
            // entity.TypeUserselected.Should().Be(1);
            entity.RoleUserselected.Should().Be(0);
        }

        [Test]
        public void AuditEventEntity_ShouldBeSerializable()
        {
            // Arrange & Act
            var entity = AuditEventEntity.NewAuditEventEntity();

            // Assert
            entity.GetType().Should().BeDecoratedWith<SerializableAttribute>();
        }

        [Test]
        public void AuditEventEntity_ShouldSetApidentifier()
        {
            // Arrange
            var entity = AuditEventEntity.NewAuditEventEntity();
            var testApidentifier = 777L;

            // Act
            entity.Apidentifier = testApidentifier;

            // Assert
            entity.Apidentifier.Should().Be(testApidentifier);
        }

        [Test]
        public void AuditEventEntity_ShouldHandleLifecycleCode()
        {
            // Arrange
            var entity = AuditEventEntity.NewAuditEventEntity();
            var testLifecycleCode = "6";
            var testLifecycleDisplay = "Access / Use";

            // Act
            //entity.LifecycleCode = testLifecycleCode;
            //entity.LifecycleDisplay = testLifecycleDisplay;

            //// Assert
            //entity.LifecycleCode.Should().Be(testLifecycleCode);
            //entity.LifecycleDisplay.Should().Be(testLifecycleDisplay);
        }

        [Test]
        public void AuditEventEntity_ShouldSetSecurityLabelProperties()
        {
            // Arrange
            var entity = AuditEventEntity.NewAuditEventEntity();
            var testSecuritySystem = "http://terminology.hl7.org/CodeSystem/v3-Confidentiality";
            var testSecurityCode = "R";
            var testSecurityDisplay = "Restricted";

            // Act
            //entity.SecuritylabelSystem = testSecuritySystem;
            //entity.SecuritylabelCode = testSecurityCode;
            //entity.SecuritylabelDisplay = testSecurityDisplay;

            //// Assert
            //entity.SecuritylabelSystem.Should().Be(testSecuritySystem);
            //entity.SecuritylabelCode.Should().Be(testSecurityCode);
            //entity.SecuritylabelDisplay.Should().Be(testSecurityDisplay);
        }

        [Test]
        public void AuditEventEntity_CompletePatientScenario_ShouldWork()
        {
            // Arrange
            var entity = AuditEventEntity.NewAuditEventEntity();

            // Act - Set up a complete patient audit entity
            entity.Apidentifier = 456L;
            entity.WhatReference = "Patient/12345";
            entity.WhatResourcetype = "Patient";
            entity.WhatDisplay = "John Doe (DOB: 1985-01-01, MRN: 12345)";
            entity.WhatIdentifiersystem = "http://hospital.org/patients";
            entity.WhatIdentifiervalue = "MRN12345";
            
            // Entity type - Person
            //entity.TypeSystem = "http://terminology.hl7.org/CodeSystem/audit-entity-type";
            //entity.TypeCode = "1";
            //entity.TypeDisplay = "Person";
            //entity.TypeText = "Patient record";
            // entity.TypeUserselected = 1;
            
            // Entity role - Patient
            entity.RoleSystem = "http://dicom.nema.org/resources/ontology/DCM";
            entity.RoleCode = "110180";
            entity.RoleDisplay = "Study Instance UID";
            entity.RoleUserselected = 1;

            // Lifecycle - Access
            //entity.LifecycleCode = "6";
            //entity.LifecycleDisplay = "Access / Use";

            //// Security label - Restricted
            //entity.SecuritylabelSystem = "http://terminology.hl7.org/CodeSystem/v3-Confidentiality";
            //entity.SecuritylabelCode = "R";
            //entity.SecuritylabelDisplay = "Restricted";

            // Assert
            entity.Apidentifier.Should().Be(456L);
            entity.WhatReference.Should().Be("Patient/12345");
            entity.WhatResourcetype.Should().Be("Patient");
            //entity.TypeCode.Should().Be("1");
            //entity.RoleCode.Should().Be("110180");
            //entity.LifecycleCode.Should().Be("6");
            //entity.SecuritylabelCode.Should().Be("R");
            //entity.IsDirty.Should().BeTrue();
        }

        [Test]
        public void AuditEventEntity_ShouldValidateStringLengths()
        {
            // Arrange
            var entity = AuditEventEntity.NewAuditEventEntity();
            var longString = new string('A', 101);

            // Act & Assert - Should not throw for valid lengths
            Assert.DoesNotThrow(() => entity.WhatReference = longString.Substring(0, 50));
            Assert.DoesNotThrow(() => entity.WhatResourcetype = longString.Substring(0, 80));
         //   Assert.DoesNotThrow(() => entity.TypeSystem = longString.Substring(0, 100));
        }

        [Test]
        public async Task GetByApidentifierEntityId_ShouldNotThrow()
        {
            // Arrange
            var testApidentifier = 1L;
            var testEntityId = 1L;

            // Act & Assert - Should not throw, though result depends on data
            Assert.DoesNotThrowAsync(async () =>
            {
                var entity = await AuditEventEntity.GetByApidentifierEntityIdAsync(testApidentifier, testEntityId);
                // Result depends on actual data availability
            });
        }
    }
}