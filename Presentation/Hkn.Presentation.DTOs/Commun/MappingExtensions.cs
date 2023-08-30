using AutoMapper;
using Hkn.Application.Common.Models;

namespace Hkn.Presentation.DTOs.Commun
{
    public static class MappingExtensions
    {
        public static IMappingExpression<TSource, TDestination> ConfigureSupprimable<TSource, TDestination>(
            this IMappingExpression<TSource, TDestination> mappingExpression
            )
            where TDestination : ISupprimable
            where TSource : class
        {
            mappingExpression
                .ForMember(m => m.SuppressionDate, dto => dto.Ignore())
                .ForMember(m => m.EstSupprime, dto => dto.Ignore());

            return mappingExpression;
        }

        public static IMappingExpression<TSource, TDestination> ConfigureAuditable<TSource, TDestination>(
            this IMappingExpression<TSource, TDestination> mappingExpression
            )
            where TDestination : IAuditable
            where TSource : class
        {
            mappingExpression
                .ForMember(m => m.DerniereModificationDate, dto => dto.Ignore())
                .ForMember(m => m.CreationDate, dto => dto.Ignore());

            return mappingExpression;
        }
    }
}
