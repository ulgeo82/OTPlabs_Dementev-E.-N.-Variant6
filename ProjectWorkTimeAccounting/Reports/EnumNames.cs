using ProjectWorkTimeAccounting.Entities.Enums;

namespace ProjectWorkTimeAccounting.Reports;

// Русские названия значений перечислений для отчетов
internal static class EnumNames
{
    public static string GetName(EmployeePost employeePost) => employeePost switch
    {
        EmployeePost.Manager => "Менеджер",
        EmployeePost.Developer => "Разработчик",
        _ => "Не указана"
    };

    public static string GetName(ProjectType projectType) => projectType switch
    {
        ProjectType.Maintenance => "Сопровождение",
        ProjectType.OwnProduct => "Собственный продукт",
        _ => "Не указан"
    };
}
