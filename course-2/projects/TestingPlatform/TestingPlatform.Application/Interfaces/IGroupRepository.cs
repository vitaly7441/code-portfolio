using System;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Domain.Models;

namespace TestingPlatform.Application.Interfaces
{
    public interface IGroupRepository
    {
        /// <summary>
        /// Получить все группы.
        /// </summary>
        /// <returns>Массив групп.</returns>
        Task<List<GroupDto>> GetAllAsync();

        /// <summary>
        /// Получить группу по id.
        /// </summary>
        /// <param name="id">Идентификатор группы</param>
        /// <returns></returns>
        Task<GroupDto> GetByIdAsync(int id);

        /// <summary>
        /// Создать новую группу.
        /// </summary>
        /// <param name="group">Модель создания новой группы.</param>
        /// <returns>Идентификатор новой группы .</returns>
        Task<int> CreateAsync(GroupDto group);

        /// <summary>
        /// Обновить информацию о группе.
        /// </summary>
        /// <param name="group">Модель обновления группы.</param>
        Task UpdateAsync(GroupDto group);

        /// <summary>
        /// Удалить группу.
        /// </summary>
        /// <param name="id">Идентификатор группы.</param>
        Task DeleteAsync(int id);
    }
}