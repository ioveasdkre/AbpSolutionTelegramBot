using AutoMapper;
using AbpSolutionTelegram.Books;

namespace AbpSolutionTelegram;

public class AbpSolutionTelegramApplicationAutoMapperProfile : Profile
{
    public AbpSolutionTelegramApplicationAutoMapperProfile()
    {
        CreateMap<Book, BookDto>();
        CreateMap<CreateUpdateBookDto, Book>();
        /* You can configure your AutoMapper mapping configuration here.
         * Alternatively, you can split your mapping configurations
         * into multiple profile classes for a better organization. */
    }
}
