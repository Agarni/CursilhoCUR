using System.ComponentModel;

namespace MCC_CUR_NET9.Models;

public enum Equipe
{
    Vanguarda,
    Retaguarda,
    
    [Description("Auxiliar Vanguarda")]
    AuxiliarVanguarda,
    
    [Description("Auxiliar Retaguarda")]
    AuxiliarRetaguarda,
}

public enum Sexo
{
    Masculino,
    Feminino
}

public enum EstadoCivil
{
    Solteiro,
    Casado,
    Separado,
    Divorciado,
    
    [Description("Viúvo")]
    Viuvo,
    
    [Description("2ª união")]
    SegundaUniao
}

public enum NivelEscolaridade
{
    [Description("Não informado")]
    NaoInformado,
    
    [Description("Fundamental incompleto")]
    FundamentalIncompleto,
    
    [Description("Fundamental completo")]
    FundamentalCompleto,
    
    [Description("Médio incompleto")]
    MedioIncompleto,
    
    [Description("Médio completo")]
    MedioCompleto,
    
    [Description("Superior incompleto")]
    SuperiorIncompleto,
    
    [Description("Superior completo")]
    SuperiorCompleto,
    
    [Description("Pós-graduação")]
    PosGraduacao
}

public enum TipoFuncao
{
    [Description("Responsável")]
    Responsavel,
    
    Coordenador,
    Base,
    
    [Description("Diretor Espiritual")]
    DiretorEspiritual,
    
    [Description("Auxiliar Religioso (a)")]
    AuxiliarReligioso,
}