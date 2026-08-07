using AutoMapper;
using EduLink.Application.Common.Exceptions;
using EduLink.Application.DTOs.Assignment;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Application.Interfaces.Services.Assignment;
using EduLink.Domain.Assessments.Aggregates;
using Microsoft.Extensions.Logging;

namespace EduLink.Infrastructure.Services.Assignments
{
    public class AssignmentService : IAssignmentService
    {
        private readonly IAssignmentRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<AssignmentService> _logger;

        public AssignmentService(IAssignmentRepository repository, 
            IUnitOfWork unitOfWork, 
            IMapper mapper, 
            ILogger<AssignmentService> logger)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<AssignmentDto> CreateAsync(CreateAssignmentDto dto, CancellationToken cancellationToken = default)
        {
            var assignment = new Assignment(
            dto.ClassroomId,
            dto.Title,
            dto.Description,
            dto.DueDate,
            dto.MaxScore,
            dto.AllowLate);

            await _repository
                .AddAsync(assignment, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Assignment {AssignmentId} created for classroom {ClassroomId}",
            assignment.Id, dto.ClassroomId);

            return _mapper.Map<AssignmentDto>(assignment);
        }

        public async Task DeleteAsync(
        Guid assignmentId,
        CancellationToken cancellationToken = default)
        {
            var assignment = await _repository
                .GetByIdAsync(assignmentId, cancellationToken)
                ?? throw new NotFoundException($"Assignment with ID {assignmentId} not found.");

            _repository.Remove(assignment); 

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Assignment {AssignmentId} deleted", assignmentId);
        }

        public async Task<IReadOnlyCollection<AssignmentDto>> GetByClassroomIdAsync(Guid classroomId, CancellationToken cancellationToken = default)
        {
            var assignments = await _repository.GetByClassroomIdAsync(classroomId, cancellationToken);
            return _mapper.Map<IReadOnlyCollection<AssignmentDto>>(assignments);
        }

        public async Task<AssignmentDto> GetByIdAsync(Guid assignmentId, CancellationToken cancellationToken = default)
        {
            var assignment = await _repository.GetByIdAsync(assignmentId, cancellationToken)
            ?? throw new NotFoundException($"Assignment with ID {assignmentId} not found.");

            return _mapper.Map<AssignmentDto>(assignment);
        }

        public async Task<AssignmentDto> UpdateAsync(Guid assignmentId, UpdateAssignmentDto dto, CancellationToken cancellationToken = default)
        {
            var assignment = await _repository.GetByIdAsync(assignmentId, cancellationToken)
            ?? throw new NotFoundException($"Assignment with ID {assignmentId} not found.");

            // Use domain behavior method
            assignment.UpdateDetails(
                dto.Title,
                dto.Description,
                dto.DueDate,
                dto.MaxScore,
                dto.AllowLate);

            _repository.Update(assignment);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return _mapper.Map<AssignmentDto>(assignment);
        }
    }
}
