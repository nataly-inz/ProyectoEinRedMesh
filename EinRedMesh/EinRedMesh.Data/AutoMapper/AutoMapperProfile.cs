using AutoMapper;
using Ein.Dtos;
using Ein.Entidades;

namespace EinRedMesh.Data.AutoMapper
{
    public class AutoMapperProfile:Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<GeneracionSetDto, GeneracionEntity>()
                .ForMember(campo => campo.EstaActivo, asignar => asignar.MapFrom(valor => true));
            CreateMap<GeneracionEntity, GeneracionGetDto>();


            CreateMap<GrupoSetDto, GrupoEntity>()
                .ForMember(campo => campo.EstaActivo, asignar => asignar.MapFrom(valor => true));
            CreateMap<GrupoEntity, GrupoGetDto>()
         .ForMember(campo => campo.NombreGeneracion, asignar => asignar.MapFrom(valor => valor.Generacion.Nombre));



            CreateMap<AlumnoSetDto, AlumnoEntity>();

            CreateMap<AlumnoEntity, AlumnoGetDto>()
            .ForMember(x => x.NombreCompleto,
            opt => opt.MapFrom(x => x.Nombre + " " + x.ApellidoPaterno + " " + x.ApellidoMaterno))
            .ForMember(x => x.NombreGrupo,
            opt => opt.MapFrom(x => x.Grupo.Nombre));



        }
    }
}
