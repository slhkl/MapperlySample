using Data.Dtos.Schools;
using Data.Models;
using Riok.Mapperly.Abstractions;

namespace Data.Mapping
{
    public partial class Mapper
    {
        [MapProperty(nameof(School.Id), nameof(SchoolGetDto.SchoolId))]
        [MapProperty(nameof(School.Name), nameof(SchoolGetDto.SchoolName))]
        [MapperIgnoreSource(nameof(School.Type))]
        public partial SchoolGetDto Map(School school);

        [MapProperty(nameof(SchoolAddDto.SchoolName), nameof(School.Name))]
        [MapValue(nameof(School.Type), 1)]
        [MapperIgnoreTarget(nameof(School.Id))]
        public partial School Map(SchoolAddDto schoolAddDto);

        [MapProperty(nameof(SchoolUpdateDto.SchoolId), nameof(School.Id))]
        [MapProperty(nameof(SchoolUpdateDto.SchoolName), nameof(School.Name))]
        [MapperIgnoreTarget(nameof(School.Type))]
        public partial void Map(SchoolUpdateDto schoolUpdateDto, School school);
    }
}
