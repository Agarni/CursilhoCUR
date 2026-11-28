using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace MCC_CUR_NET9.Services;

public static class ValidacaoCadastro
{
    public static bool PeriodosValidos(DateTime inicioInscricoes, DateTime fimInscricoes, DateTime inicioCursilho, DateTime fimCursilho) =>
        inicioInscricoes != default && fimInscricoes != default && inicioCursilho != default && fimCursilho != default &&
        inicioInscricoes.Date <= fimInscricoes.Date && fimInscricoes.Date < inicioCursilho.Date && inicioCursilho.Date <= fimCursilho.Date;

    public static bool TaxaValida(string texto, System.Globalization.CultureInfo cultura, out decimal valor)
    {
        const System.Globalization.NumberStyles estilo = System.Globalization.NumberStyles.AllowLeadingWhite | System.Globalization.NumberStyles.AllowTrailingWhite | System.Globalization.NumberStyles.AllowLeadingSign | System.Globalization.NumberStyles.AllowDecimalPoint;
        return decimal.TryParse(texto, estilo, cultura, out valor) && valor >= 0 && valor <= 99999999.99m && decimal.Round(valor, 2) == valor;
    }

    // Valida apenas propriedades escalares: relacionamentos são verificados pelos IDs dos formulários.
    public static string? PrimeiroErro(object cadastro)
    {
        foreach (var propriedade in cadastro.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            var atributos = propriedade.GetCustomAttributes<ValidationAttribute>().ToArray();
            if (atributos.Length == 0 || propriedade.GetIndexParameters().Length != 0)
                continue;

            var tipo = Nullable.GetUnderlyingType(propriedade.PropertyType) ?? propriedade.PropertyType;
            if (tipo != typeof(string) && !tipo.IsValueType)
                continue;

            var contexto = new ValidationContext(cadastro) { MemberName = propriedade.Name };
            var resultados = new List<ValidationResult>();
            if (!Validator.TryValidateProperty(propriedade.GetValue(cadastro), contexto, resultados))
            {
                var limite = atributos.OfType<MaxLengthAttribute>().FirstOrDefault();
                if (limite != null && limite.ErrorMessage == null && propriedade.GetValue(cadastro) is string texto && texto.Length > limite.Length)
                    return $"O campo {propriedade.Name} deve ter no máximo {limite.Length} caracteres.";
                return resultados[0].ErrorMessage;
            }
        }

        return null;
    }
}
