using Microsoft.Extensions.Logging;
using SwiftMT103Api2.DTOs;
using SwiftMT103Api2.Models;
using SwiftMT103Api2.Parsers;
using SwiftMT103Api2.Repositories.Interfaces;
using SwiftMT103Api2.Services.Interfaces;

namespace SwiftMT103Api2.Services
{
    public class MT103Service : IMT103Service
    {
        private readonly IMT103Repository _repository;
        private readonly MT103Parser _parser;
        private readonly ILogger<MT103Service> _logger;

        public MT103Service(IMT103Repository repository, ILogger<MT103Service> logger)
        {
            _repository = repository;
            _parser = new MT103Parser();
            _logger = logger;
        }

        public async Task<MT103MessageDto> ProcessMessageAsync(string rawMessage)
        {
            _logger.LogInformation("Starting to process MT103 message");

            // Парсваме съобщението
            MT103Message message;
            try
            {
                message = _parser.Parse(rawMessage);
                _logger.LogInformation("Successfully parsed MT103 message with reference: {Reference}", message.Field20);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to parse MT103 message");
                throw;
            }

            // Записваме в базата
            try
            {
                var id = await _repository.SaveAsync(message);
                message.Id = id;
                _logger.LogInformation("Successfully saved MT103 message with Id: {Id}", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save MT103 message to database");
                throw;
            }

            return MapToDto(message);
        }

        public async Task<MT103MessageDto?> GetByIdAsync(int id)
        {
            _logger.LogInformation("Fetching MT103 message with Id: {Id}", id);
            var message = await _repository.GetByIdAsync(id);
            if (message == null)
            {
                _logger.LogWarning("MT103 message with Id: {Id} was not found", id);
                return null;
            }
            return MapToDto(message);
        }

        public async Task<IEnumerable<MT103MessageDto>> GetAllAsync()
        {
            _logger.LogInformation("Fetching all MT103 messages");
            var messages = await _repository.GetAllAsync();
            return messages.Select(MapToDto);
        }

        private MT103MessageDto MapToDto(MT103Message message)
        {
            return new MT103MessageDto
            {
                Id = message.Id,
                TransactionReference = message.Field20,
                BankOperationCode = message.Field23B,
                ValueDate = message.Field32ADate,
                Currency = message.Field32ACurrency,
                Amount = message.Field32AAmount,
                OrderingCustomerAccount = message.Field50AccountNumber,
                OrderingCustomerName = message.Field50Name,
                OrderingCustomerAddress = message.Field50Address,
                BeneficiaryAccount = message.Field59AccountNumber,
                BeneficiaryName = message.Field59Name,
                BeneficiaryAddress = message.Field59Address,
                RemittanceInfo = message.Field70,
                ChargeDetails = message.Field71A,
                CreatedAt = message.CreatedAt
            };
        }
    }
}