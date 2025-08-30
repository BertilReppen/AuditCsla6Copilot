using System;
using System.Threading.Tasks;
using Csla;

namespace Audit.Version5.Services
{
    /// <summary>
    /// Service interface for managing AuditEvent data portal operations
    /// </summary>
    public interface IAuditEventDataService
    {
        // Synchronous operations
        AuditEvent CreateNew();
        AuditEvent GetByApidentifier(long apidentifier);
        void Delete(long apidentifier);
        bool Exists(AuditEventCriteria criteria);
        
        // Asynchronous operations
        Task<AuditEvent> CreateNewAsync();
        Task<AuditEvent> GetByApidentifierAsync(long apidentifier);
        Task DeleteAsync(long apidentifier);
        Task<bool> ExistsAsync(AuditEventCriteria criteria);
    }
    
    /// <summary>
    /// Service interface for managing AuditEventAgent data portal operations
    /// </summary>
    public interface IAuditEventAgentDataService
    {
        // Synchronous operations
        AuditEventAgent CreateNew();
        AuditEventAgent GetByApidentifierAgentId(long apidentifier, long agentId);
        
        // Asynchronous operations
        Task<AuditEventAgent> CreateNewAsync();
        Task<AuditEventAgent> GetByApidentifierAgentIdAsync(long apidentifier, long agentId);
    }
    
    /// <summary>
    /// Service interface for managing AuditEventEntity data portal operations
    /// </summary>
    public interface IAuditEventEntityDataService
    {
        // Synchronous operations
        AuditEventEntity CreateNew();
        AuditEventEntity GetByApidentifierEntityId(long apidentifier, long entityId);
        
        // Asynchronous operations
        Task<AuditEventEntity> CreateNewAsync();
        Task<AuditEventEntity> GetByApidentifierEntityIdAsync(long apidentifier, long entityId);
    }
    
    /// <summary>
    /// Service interface for managing AuditEventAgentList data portal operations
    /// </summary>
    public interface IAuditEventAgentListDataService
    {
        // Synchronous operations
        AuditEventAgentList CreateNewList();
        AuditEventAgentList GetByApidentifierAgentId(long apidentifier, long agentId);
        AuditEventAgentList GetByApidentifier(long apidentifier);
        AuditEventAgentList GetByCriteria(AuditEventCriteria criteria);
        AuditEventAgentList GetAll();
        
        // Asynchronous operations
        Task<AuditEventAgentList> CreateNewListAsync();
        Task<AuditEventAgentList> GetByApidentifierAgentIdAsync(long apidentifier, long agentId);
        Task<AuditEventAgentList> GetByApidentifierAsync(long apidentifier);
        Task<AuditEventAgentList> GetByCriteriaAsync(AuditEventCriteria criteria);
        Task<AuditEventAgentList> GetAllAsync();
    }
    
    /// <summary>
    /// Service interface for managing AuditEventEntityList data portal operations
    /// </summary>
    public interface IAuditEventEntityListDataService
    {
        // Synchronous operations
        AuditEventEntityList CreateNewList();
        AuditEventEntityList GetByApidentifierEntityId(long apidentifier, long entityId);
        AuditEventEntityList GetByApidentifier(long apidentifier);
        AuditEventEntityList GetByCriteria(AuditEventCriteria criteria);
        AuditEventEntityList GetAll();
        
        // Asynchronous operations
        Task<AuditEventEntityList> CreateNewListAsync();
        Task<AuditEventEntityList> GetByApidentifierEntityIdAsync(long apidentifier, long entityId);
        Task<AuditEventEntityList> GetByApidentifierAsync(long apidentifier);
        Task<AuditEventEntityList> GetByCriteriaAsync(AuditEventCriteria criteria);
        Task<AuditEventEntityList> GetAllAsync();
    }
    
    /// <summary>
    /// Service interface for managing command operations
    /// </summary>
    public interface IAuditEventCommandService
    {
        bool CheckExists(AuditEventCriteria criteria);
        Task<bool> CheckExistsAsync(AuditEventCriteria criteria);
        long CountAgents(AuditEventCriteria criteria);
        long CountEntities(AuditEventCriteria criteria);
        long GetAgentCount(AuditEventCriteria criteria);
        long GetEntityCount(AuditEventCriteria criteria);
    }
}
