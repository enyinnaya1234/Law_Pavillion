using AutoMapper;
using LawPavillion.Api.Dtos;
using LawPavillion.Api.Models;

namespace LawPavillion.Api.Mapping;

public class BookProfile : Profile
{
    public BookProfile()
    {
        CreateMap<Book, BookDto>();
        CreateMap<BookCreateUpdateDto, Book>();
    }
}

