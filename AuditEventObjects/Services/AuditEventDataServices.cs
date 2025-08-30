using System;
using System.Threading.Tasks;
using Csla;
using Microsoft.Extensions.DependencyInjection;

namespace Audit.Version5.Services
{
    /// <summary>
    /// Implementation of IAuditEventDataService using manual dependency injection
    /// </summary>
    public class AuditEventDataService : IAuditEventDataService
    {
        private readonly IDataPortal<AuditEvent> _dataPortal;
        private readonly IDataPortal<AuditEventExistsCommand> _commandPortal;

        public AuditEventDataService(
            IDataPortal<AuditEvent> dataPortal,
            IDataPortal<AuditEventExistsCommand> commandPortal)
        {
            _dataPortal = dataPortal ?? throw new ArgumentNullException(nameof(dataPortal));
            _commandPortal = commandPortal ?? throw new ArgumentNullException(nameof(commandPortal));
        }

        public AuditEvent CreateNew()
        {
            return _dataPortal.Create();
        }

        public AuditEvent GetByApidentifier(long apidentifier)
        {
            var criteria = new AuditEventCriteria { Apidentifier = apidentifier };
            return _dataPortal.Fetch(criteria);
        }

        public void Delete(long apidentifier)
        {
            var criteria = new AuditEventCriteria { Apidentifier = apidentifier };
            _dataPortal.Delete(criteria);
        }

        public bool Exists(AuditEventCriteria criteria)
        {
            var cmd = _commandPortal.Create(criteria);
            var result = _commandPortal.Execute(cmd);
            return result.Result;
        }

        public async Task<AuditEvent> CreateNewAsync()
        {
            return await _dataPortal.CreateAsync();
        }

        public async Task<AuditEvent> GetByApidentifierAsync(long apidentifier)
        {
            var criteria = new AuditEventCriteria { Apidentifier = apidentifier };
            return await _dataPortal.FetchAsync(criteria);
        }

        public async Task DeleteAsync(long apidentifier)
        {
            var criteria = new AuditEventCriteria { Apidentifier = apidentifier };
            await _dataPortal.DeleteAsync(criteria);
        }

        public async Task<bool> ExistsAsync(AuditEventCriteria criteria)
        {
            var cmd = _commandPortal.Create(criteria);
            var result = await _commandPortal.ExecuteAsync(cmd);
            return result.Result;
        }
    }

    /// <summary>
    /// Implementation of IAuditEventAgentDataService using manual dependency injection
    /// </summary>
    public class AuditEventAgentDataService : IAuditEventAgentDataService
    {
        private readonly IDataPortal<AuditEventAgent> _dataPortal;

        public AuditEventAgentDataService(IDataPortal<AuditEventAgent> dataPortal)
        {
            _dataPortal = dataPortal ?? throw new ArgumentNullException(nameof(dataPortal));
        }

        public AuditEventAgent CreateNew()
        {
            return _dataPortal.Create();
        }

        public AuditEventAgent GetByApidentifierAgentId(long apidentifier, long agentId)
        {
            var criteria = new AuditEventCriteria { Apidentifier = apidentifier, AgentId = agentId };
            return _dataPortal.Fetch(criteria);
        }

        public async Task<AuditEventAgent> CreateNewAsync()
        {
            return await _dataPortal.CreateAsync();
        }

        public async Task<AuditEventAgent> GetByApidentifierAgentIdAsync(long apidentifier, long agentId)
        {
            var criteria = new AuditEventCriteria { Apidentifier = apidentifier, AgentId = agentId };
            return await _dataPortal.FetchAsync(criteria);
        }
    }

    /// <summary>
    /// Implementation of IAuditEventEntityDataService using manual dependency injection
    /// </summary>
    public class AuditEventEntityDataService : IAuditEventEntityDataService
    {
        private readonly IDataPortal<AuditEventEntity> _dataPortal;

        public AuditEventEntityDataService(IDataPortal<AuditEventEntity> dataPortal)
        {
            _dataPortal = dataPortal ?? throw new ArgumentNullException(nameof(dataPortal));
        }

        public AuditEventEntity CreateNew()
        {
            return _dataPortal.Create();
        }

        public AuditEventEntity GetByApidentifierEntityId(long apidentifier, long entityId)
        {
            var criteria = new AuditEventCriteria { Apidentifier = apidentifier, EntityId = entityId };
            return _dataPortal.Fetch(criteria);
        }

        public async Task<AuditEventEntity> CreateNewAsync()
        {
            return await _dataPortal.CreateAsync();
        }

        public async Task<AuditEventEntity> GetByApidentifierEntityIdAsync(long apidentifier, long entityId)
        {
            var criteria = new AuditEventCriteria { Apidentifier = apidentifier, EntityId = entityId };
            return await _dataPortal.FetchAsync(criteria);
        }
    }

    /// <summary>
    /// Implementation of IAuditEventAgentListDataService using manual dependency injection
    /// </summary>
    public class AuditEventAgentListDataService : IAuditEventAgentListDataService
    {
        private readonly IDataPortal<AuditEventAgentList> _dataPortal;

        public AuditEventAgentListDataService(IDataPortal<AuditEventAgentList> dataPortal)
        {
            _dataPortal = dataPortal ?? throw new ArgumentNullException(nameof(dataPortal));
        }

        public AuditEventAgentList CreateNewList()
        {
            return _dataPortal.Create();
        }

        public AuditEventAgentList GetByApidentifierAgentId(long apidentifier, long agentId)
        {
            var criteria = new AuditEventCriteria { Apidentifier = apidentifier, AgentId = agentId };
            return _dataPortal.Fetch(criteria);
        }

        public AuditEventAgentList GetByApidentifier(long apidentifier)
        {
            var criteria = new AuditEventCriteria { Apidentifier = apidentifier };
            return _dataPortal.Fetch(criteria);
        }

        public AuditEventAgentList GetByCriteria(AuditEventCriteria criteria)
        {
            return _dataPortal.Fetch(criteria);
        }

        public AuditEventAgentList GetAll()
        {
            return _dataPortal.Fetch(new AuditEventCriteria());
        }

        public async Task<AuditEventAgentList> CreateNewListAsync()
        {
            return await _dataPortal.CreateAsync();
        }

        public async Task<AuditEventAgentList> GetByApidentifierAgentIdAsync(long apidentifier, long agentId)
        {
            var criteria = new AuditEventCriteria { Apidentifier = apidentifier, AgentId = agentId };
            return await _dataPortal.FetchAsync(criteria);
        }

        public async Task<AuditEventAgentList> GetByApidentifierAsync(long apidentifier)
        {
            var criteria = new AuditEventCriteria { Apidentifier = apidentifier };
            return await _dataPortal.FetchAsync(criteria);
        }

        public async Task<AuditEventAgentList> GetByCriteriaAsync(AuditEventCriteria criteria)
        {
            return await _dataPortal.FetchAsync(criteria);
        }

        public async Task<AuditEventAgentList> GetAllAsync()
        {
            return await _dataPortal.FetchAsync(new AuditEventCriteria());
        }
    }

    /// <summary>
    /// Implementation of IAuditEventEntityListDataService using manual dependency injection
    /// </summary>
    public class AuditEventEntityListDataService : IAuditEventEntityListDataService
    {
        private readonly IDataPortal<AuditEventEntityList> _dataPortal;

        public AuditEventEntityListDataService(IDataPortal<AuditEventEntityList> dataPortal)
        {
            _dataPortal = dataPortal ?? throw new ArgumentNullException(nameof(dataPortal));
        }

        public AuditEventEntityList CreateNewList()
        {
            return _dataPortal.Create();
        }

        public AuditEventEntityList GetByApidentifierEntityId(long apidentifier, long entityId)
        {
            var criteria = new AuditEventCriteria { Apidentifier = apidentifier, EntityId = entityId };
            return _dataPortal.Fetch(criteria);
        }

        public AuditEventEntityList GetByApidentifier(long apidentifier)
        {
            var criteria = new AuditEventCriteria { Apidentifier = apidentifier };
            return _dataPortal.Fetch(criteria);
        }

        public AuditEventEntityList GetByCriteria(AuditEventCriteria criteria)
        {
            return _dataPortal.Fetch(criteria);
        }

        public AuditEventEntityList GetAll()
        {
            return _dataPortal.Fetch(new AuditEventCriteria());
        }

        public async Task<AuditEventEntityList> CreateNewListAsync()
        {
            return await _dataPortal.CreateAsync();
        }

        public async Task<AuditEventEntityList> GetByApidentifierEntityIdAsync(long apidentifier, long entityId)
        {
            var criteria = new AuditEventCriteria { Apidentifier = apidentifier, EntityId = entityId };
            return await _dataPortal.FetchAsync(criteria);
        }

        public async Task<AuditEventEntityList> GetByApidentifierAsync(long apidentifier)
        {
            var criteria = new AuditEventCriteria { Apidentifier = apidentifier };
            return await _dataPortal.FetchAsync(criteria);
        }

        public async Task<AuditEventEntityList> GetByCriteriaAsync(AuditEventCriteria criteria)
        {
            return await _dataPortal.FetchAsync(criteria);
        }

        public async Task<AuditEventEntityList> GetAllAsync()
        {
            return await _dataPortal.FetchAsync(new AuditEventCriteria());
        }
    }

    /// <summary>
    /// Implementation of IAuditEventCommandService using manual dependency injection
    /// </summary>
    public class AuditEventCommandService : IAuditEventCommandService
    {
        private readonly IDataPortal<AuditEventExistsCommand> _existsCommandPortal;
        private readonly IDataPortal<AuditEventAgentCountCommand> _agentCountCommandPortal;
        private readonly IDataPortal<AuditEventEntityCountCommand> _entityCountCommandPortal;

        public AuditEventCommandService(
            IDataPortal<AuditEventExistsCommand> existsCommandPortal,
            IDataPortal<AuditEventAgentCountCommand> agentCountCommandPortal,
            IDataPortal<AuditEventEntityCountCommand> entityCountCommandPortal)
        {
            _existsCommandPortal = existsCommandPortal ?? throw new ArgumentNullException(nameof(existsCommandPortal));
            _agentCountCommandPortal = agentCountCommandPortal ?? throw new ArgumentNullException(nameof(agentCountCommandPortal));
            _entityCountCommandPortal = entityCountCommandPortal ?? throw new ArgumentNullException(nameof(entityCountCommandPortal));
        }

        public bool CheckExists(AuditEventCriteria criteria)
        {
            var cmd = _existsCommandPortal.Create(criteria);
            var result = _existsCommandPortal.Execute(cmd);
            return result.Result;
        }

        public async Task<bool> CheckExistsAsync(AuditEventCriteria criteria)
        {
            var cmd = _existsCommandPortal.Create(criteria);
            var result = await _existsCommandPortal.ExecuteAsync(cmd);
            return result.Result;
        }

        public long CountAgents(AuditEventCriteria criteria)
        {
            // Delegate to the static factory method which properly uses DataPortal
            return AuditEventAgentCountCommand.Execute(criteria);
        }

        public long CountEntities(AuditEventCriteria criteria)
        {
            // Delegate to the static factory method which properly uses DataPortal
            return AuditEventEntityCountCommand.Execute(criteria);
        }

        public long GetAgentCount(AuditEventCriteria criteria)
        {
            // Delegate to the static factory method which properly uses DataPortal
            return AuditEventAgentCountCommand.Execute(criteria);
        }

        public long GetEntityCount(AuditEventCriteria criteria)
        {
            // Delegate to the static factory method which properly uses DataPortal
            return AuditEventEntityCountCommand.Execute(criteria);
        }
    }
}
