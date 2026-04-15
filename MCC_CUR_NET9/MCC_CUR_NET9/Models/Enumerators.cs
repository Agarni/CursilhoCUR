using System.ComponentModel;

namespace MCC_CUR_NET9.Models;

public enum Equipe
{
    Vanguarda,
    Retaguarda,
    
    [Description("Auxiliar Vanguarda")]
    AuxiliarVanguarda,
    
    [Description("Auxiliar Vanguarda")]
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
    
    [Description("Responsável de grupo")]
    ResponsavelGrupo,
    
    Coordenador,
    Base,
    
    [Description("Assessor Eclesiástico")]
    AssessorEclesiastico,
    
    [Description("Ligação")]
    Ligacao,
    
    [Description("Secretário(a)")]
    Secretario,
    
    [Description("Responsável Fogão")]
    Fogao,
    
    [Description("Diretor Espiritual")]
    DiretorEspiritual,
    
    Copa,
    Auxiliar,
    
    [Description("Atualização")]
    Atualizacao,
}