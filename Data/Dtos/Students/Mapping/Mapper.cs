using Data.Dtos.Students;
using Data.Models;
using Riok.Mapperly.Abstractions;

namespace Data.Mapping
{
    public partial class Mapper
    {
        [MapProperty(nameof(Student.Id), nameof(StudentGetDto.StudentId))]
        [MapProperty(nameof(Student.Name), nameof(StudentGetDto.StudentName))]
        [MapProperty(nameof(Student.Surname), nameof(StudentGetDto.StudentSurname))]
        [MapProperty(nameof(Student.Number), nameof(StudentGetDto.StudentNumber))]
        [MapperIgnoreSource(nameof(Student.Birthday))]
        public partial StudentGetDto Map(Student student);
    }
}
