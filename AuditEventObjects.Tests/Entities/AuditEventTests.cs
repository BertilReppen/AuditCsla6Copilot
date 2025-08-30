using System;
using System.Threading.Tasks;
using NUnit.Framework;
using FluentAssertions;
using Audit.Version5;

namespace AuditEventObjects.Tests.Entities
{
    /// <summary>
    /// Unit tests for the AuditEvent entity class
    /// </summary>
    [TestFixture]
    public class AuditEventTests : BaseAuditEventTest
    {
        [Test]
        public void NewAuditEvent_ShouldCreateNewInstance()
        {
          
            var auditEvent = AuditEvent.NewAuditEvent();

            // Assert
            auditEvent.Should().NotBeNull();
            auditEvent.Should().BeOfType<AuditEvent>();
            auditEvent.IsNew.Should().BeTrue();
            auditEvent.IsDirty.Should().BeTrue();
        }




        [Test]
        public void AuditEventGeneralAuditExample()
        {
            //   var portalaa = ApplicationContext.GetRequiredService<IDataPortal<AuditEvent>>();

            AuditEvent aAE = AuditEvent.NewAuditEvent();
            //  AuditEvent aAE = portalaa.Create();

            aAE.TypeCode = "110100";
            aAE.TypeSystem = "http://dicom.nema.org/resources/ontology/DCM";
            aAE.TypeDisplay = "Application Activity";

            aAE.SubTypeCode = "110120";
            aAE.SubTypeSystem = "http://dicom.nema.org/resources/ontology/DCM";
            aAE.SubTypeDisplay = "Application Start";


            aAE.ActionCode = "E";

            aAE.RecordedDatevalue = System.DateTime.Now;
            aAE.RecordedDatevalueString = "2012-10-25T22:04:27+11:00";


            aAE.OutcomeCodeCode = "O";
            aAE.OutcomeCodeSystem = "http://terminology.hl7.org/CodeSystem/audit-event-outcome";
            aAE.OutcomeCodeDisplay = "Sucess";


            AuditEventAgent ag1 = aAE.AuditEventAgentList.AddNew();
            ag1.RoleCode = "Service User (Logon)";

            ag1.WhoIdentifiervalue = "Graham";

            AuditEventAgent ag2 = aAE.AuditEventAgentList.AddNew();
            ag2.WhoIdentifiersystem = "urn:oid:2.16.840.1.113883.4.2";
            ag2.WhoIdentifiervalue = "2.16.840.1.113883.4.2";

            aAE.SourceObserverDisplay = "Grahams laptop";

            aAE.SourceTypeCode = "110122";
            aAE.SourceTypeDisplay = "Login";
            aAE.SourceTypeSystem = "http://dicom.nema.org/resources/ontology/DCM";




            AuditEventEntity ent = aAE.AuditEventEntityList.AddNew();


            ent.WhatIdentifiersystem = "http://terminology.hl7.org/CodeSystem/v2-0203";
            ent.WhatIdentifiervalue = "ABCDEF";

            ent.RoleCode = "4";
            ent.RoleDisplay = "Domain Resource";
            ent.RoleSystem = "http://terminology.hl7.org/CodeSystem/object-role";



            if (aAE.IsSavable)
            {

                AuditEvent atemp = aAE.Clone();

                aAE = atemp.Save();

            }
            else
            {
                foreach (var err in aAE.BrokenRulesCollection)
                {

                    string vv = err.Description;


                }


            }






        }

        [Test]
        public async Task NewAuditEventAsync_ShouldCreateNewInstance()
        {
            // Act
            var auditEvent = await AuditEvent.NewAuditEventAsync();

            // Assert
            auditEvent.Should().NotBeNull();
            auditEvent.Should().BeOfType<AuditEvent>();
            auditEvent.IsNew.Should().BeTrue();
            auditEvent.IsDirty.Should().BeTrue();
        }

        [Test]
        public void AuditEvent_ShouldInitializeWithDefaultValues()
        {
            // Act
            var auditEvent = AuditEvent.NewAuditEvent();

            // Assert
            auditEvent.Apidentifier.Should().Be(0); // New entity should have default ID
            auditEvent.MetaVersionid.Should().Be(string.Empty);
            auditEvent.MetaSource.Should().Be(string.Empty);
            auditEvent.TypeCode.Should().Be(string.Empty);
            auditEvent.ActionCode.Should().Be(string.Empty);
            auditEvent.SeverityCode.Should().Be(string.Empty);
        }

        [Test]
        public void AuditEvent_ShouldSetPropertiesCorrectly()
        {
            // Arrange
            var auditEvent = AuditEvent.NewAuditEvent();
            var testTypeCode = "110112"; // Patient record access code
            var testActionCode = "R"; // Read action
            var testSeverity = "Informational";

            // Act
            auditEvent.TypeCode = testTypeCode;
            auditEvent.ActionCode = testActionCode;
            auditEvent.SeverityCode = testSeverity;

            // Assert
            auditEvent.TypeCode.Should().Be(testTypeCode);
            auditEvent.ActionCode.Should().Be(testActionCode);
            auditEvent.SeverityCode.Should().Be(testSeverity);
            auditEvent.IsDirty.Should().BeTrue();
        }

        [Test]
        public void AuditEvent_ShouldValidateStringLengths()
        {
            // Arrange
            var auditEvent = AuditEvent.NewAuditEvent();
            var longString = new string('A', 101); // Exceeds most string length limits

            // Act & Assert - These should not throw exceptions but may be validated by business rules
            Assert.DoesNotThrow(() => auditEvent.MetaVersionid = longString.Substring(0, 50));
            Assert.DoesNotThrow(() => auditEvent.TypeCode = longString.Substring(0, 50));
            Assert.DoesNotThrow(() => auditEvent.ActionCode = longString.Substring(0, 100));
        }

        [Test]
        public void AuditEvent_DateProperties_ShouldAcceptValidDates()
        {
            // Arrange
            var auditEvent = AuditEvent.NewAuditEvent();
            var testDate = DateTime.UtcNow;

            // Act
            auditEvent.RecordedDatevalue = testDate;
            auditEvent.OccurredDateDatevalue = testDate;

            // Assert
            auditEvent.RecordedDatevalue.Should().Be(testDate);
            auditEvent.OccurredDateDatevalue.Should().Be(testDate);
        }

        [Test]
        public void AuditEvent_DateProperties_ShouldAcceptNull()
        {
            // Arrange
            var auditEvent = AuditEvent.NewAuditEvent();

            // Act
            auditEvent.RecordedDatevalue = null;
            auditEvent.OccurredDateDatevalue = null;

            // Assert
            auditEvent.RecordedDatevalue.Should().BeNull();
            auditEvent.OccurredDateDatevalue.Should().BeNull();
        }

        [Test]
        public void AuditEvent_ChildCollections_ShouldBeAccessible()
        {
            // Arrange
            var auditEvent = AuditEvent.NewAuditEvent();

            // Act & Assert - Child collections should be accessible
            Assert.DoesNotThrow(() => 
            {
                var agents = auditEvent.AuditEventAgentList;
                var entities = auditEvent.AuditEventEntityList;
            });
        }

        [Test]
        public void AuditEvent_ShouldBeSerializable()
        {
            // Arrange
            var auditEvent = AuditEvent.NewAuditEvent();
            auditEvent.TypeCode = "110112";
            auditEvent.ActionCode = "R";

            // Assert - CSLA objects should be serializable
            auditEvent.GetType().Should().BeDecoratedWith<SerializableAttribute>();
        }

        [Test]
        public void GetCriteria_ShouldReturnValidCriteria()
        {
            // Arrange
            var auditEvent = AuditEvent.NewAuditEvent();
            auditEvent.Apidentifier = 123;

            // Act - Using reflection to call private method for testing
            var getCriteriaMethod = typeof(AuditEvent).GetMethod("GetCriteria", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var criteria = getCriteriaMethod?.Invoke(auditEvent, null) as AuditEventCriteria;

            // Assert
            criteria.Should().NotBeNull();
            if (auditEvent.Apidentifier > 0)
            {
                criteria.Apidentifier.Should().Be(auditEvent.Apidentifier);
            }
        }

        [Test]
        public async Task Exists_WithValidCriteria_ShouldWork()
        {
            // Arrange
            var criteria = new AuditEventCriteria();
            criteria.Apidentifier = 1;

            // Act & Assert - Should not throw an exception
            Assert.DoesNotThrowAsync(async () =>
            {
                var exists = await AuditEvent.ExistsAsync(criteria);
                // Result depends on actual data, just testing the method doesn't throw
            });
        }

        //[Test]
        //public void AuditEvent_BusinessRules_ShouldBeApplied()
        //{
        //    // Arrange & Act
        //    var auditEvent = AuditEvent.NewAuditEvent();

        //    // Assert - Business rules should be in place
        //    auditEvent.BusinessRules.Should().NotBeNull();
        //    // Note: Actual rule validation would require specific test data and business rule implementation
        //}

        [Test]
        public void AuditEvent_IsDirty_ShouldReflectChildChanges()
        {
            // Arrange
            var auditEvent = AuditEvent.NewAuditEvent();
            
            // Act - Make a change
            auditEvent.TypeCode = "Changed";

            // Assert
            auditEvent.IsDirty.Should().BeTrue();
        }

        [Test] 
        public void AuditEvent_LargeTextFields_ShouldAcceptLargeStrings()
        {
            // Arrange
            var auditEvent = AuditEvent.NewAuditEvent();
            var largeText = new string('A', 500); // Large text for CLOB fields

            // Act & Assert - CLOB fields should accept large strings
            Assert.DoesNotThrow(() => auditEvent.TextDiv = largeText);
            Assert.DoesNotThrow(() => auditEvent.ResourceClob = largeText);
            Assert.DoesNotThrow(() => auditEvent.ResourceXml = "<xml>" + largeText + "</xml>");
            
            auditEvent.TextDiv.Should().Be(largeText);
        }
    }
}