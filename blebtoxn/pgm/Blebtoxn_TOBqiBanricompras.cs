/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL$
* Revisao        - $Revision$
*/
using Bergs.Pwx.Pwxoiexn;
using System;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{
    /// <summary>Dados de entrada e retorno da consulta de limite Banricompras.</summary>
    [Serializable()]
    public class TOBqiBanricompras : TOTabela
    {
        private CampoObrigatorio<Int16> codAgencia;
        private CampoObrigatorio<Int16> codEspecie;
        private CampoObrigatorio<Int32> codConta;
        private CampoOpcional<Decimal> limite;
        private CampoOpcional<Decimal> utilizado;

        /// <summary>Codigo da agencia da conta corrente.</summary>
        [XmlAttribute("cod_agencia")]
        public virtual CampoObrigatorio<Int16> CodAgencia
        {
            get
            {
                return this.codAgencia;
            }
            set
            {
                this.codAgencia = value;
            }
        }

        /// <summary>Codigo da especie da conta corrente.</summary>
        [XmlAttribute("cod_especie")]
        public virtual CampoObrigatorio<Int16> CodEspecie
        {
            get
            {
                return this.codEspecie;
            }
            set
            {
                this.codEspecie = value;
            }
        }

        /// <summary>Numero da conta corrente.</summary>
        [XmlAttribute("cod_conta")]
        public virtual CampoObrigatorio<Int32> CodConta
        {
            get
            {
                return this.codConta;
            }
            set
            {
                this.codConta = value;
            }
        }

        /// <summary>Limite contratado de Banricompras.</summary>
        [XmlAttribute("limite")]
        public virtual CampoOpcional<Decimal> Limite
        {
            get
            {
                return this.limite;
            }
            set
            {
                this.limite = value;
            }
        }

        /// <summary>Valor utilizado do limite de Banricompras.</summary>
        [XmlAttribute("utilizado")]
        public virtual CampoOpcional<Decimal> Utilizado
        {
            get
            {
                return this.utilizado;
            }
            set
            {
                this.utilizado = value;
            }
        }
    }
}
