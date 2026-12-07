/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL$
* Revisao        - $Revision$
*/
using Bergs.Pwx.Pwxoiexn;
using System;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{
    /// <summary>Dados da consulta do limite contratado consolidado.</summary>
    [Serializable()]
    public class TOConsultaLimiteContratadoConsolidado : TOTabela
    {
        #region Atributos

        #region Campos Obrigatorios
        private CampoObrigatorio<String> cpf;
        private CampoObrigatorio<Int16> agencia;
        private CampoObrigatorio<Int16> especie;
        private CampoObrigatorio<Int32> conta;
        #endregion

        #region Campos Opcionais
        private CampoOpcional<Decimal> limiteChequeEspecial;
        private CampoOpcional<Decimal> limiteCreditoUmMinuto;
        private CampoOpcional<Decimal> limiteCartaoCredito;
        private CampoOpcional<Decimal> limiteBanricompras;
        private CampoOpcional<Decimal> limiteTotalConsolidado;
        #endregion

        #endregion

        #region Propriedades

        #region Campos Obrigatorios
        /// <summary>CPF do cliente com onze digitos.</summary>
        [XmlAttribute("cpf")]
        public virtual CampoObrigatorio<String> Cpf
        {
            get
            {
                return this.cpf;
            }
            set
            {
                this.cpf = value;
            }
        }

        /// <summary>Agencia da conta corrente.</summary>
        [XmlAttribute("agencia")]
        public virtual CampoObrigatorio<Int16> Agencia
        {
            get
            {
                return this.agencia;
            }
            set
            {
                this.agencia = value;
            }
        }

        /// <summary>Especie da conta corrente.</summary>
        [XmlAttribute("especie")]
        public virtual CampoObrigatorio<Int16> Especie
        {
            get
            {
                return this.especie;
            }
            set
            {
                this.especie = value;
            }
        }

        /// <summary>Numero da conta corrente.</summary>
        [XmlAttribute("conta")]
        public virtual CampoObrigatorio<Int32> Conta
        {
            get
            {
                return this.conta;
            }
            set
            {
                this.conta = value;
            }
        }
        #endregion

        #region Campos Opcionais
        /// <summary>Limite contratado de Cheque Especial.</summary>
        [XmlAttribute("limite_cheque_especial")]
        public virtual CampoOpcional<Decimal> LimiteChequeEspecial
        {
            get
            {
                return this.limiteChequeEspecial;
            }
            set
            {
                this.limiteChequeEspecial = value;
            }
        }

        /// <summary>Limite contratado de Credito 1 Minuto.</summary>
        [XmlAttribute("limite_credito_um_minuto")]
        public virtual CampoOpcional<Decimal> LimiteCreditoUmMinuto
        {
            get
            {
                return this.limiteCreditoUmMinuto;
            }
            set
            {
                this.limiteCreditoUmMinuto = value;
            }
        }

        /// <summary>Limite contratado de Cartao de Credito.</summary>
        [XmlAttribute("limite_cartao_credito")]
        public virtual CampoOpcional<Decimal> LimiteCartaoCredito
        {
            get
            {
                return this.limiteCartaoCredito;
            }
            set
            {
                this.limiteCartaoCredito = value;
            }
        }

        /// <summary>Limite de Banricompras.</summary>
        [XmlAttribute("limite_banricompras")]
        public virtual CampoOpcional<Decimal> LimiteBanricompras
        {
            get
            {
                return this.limiteBanricompras;
            }
            set
            {
                this.limiteBanricompras = value;
            }
        }

        /// <summary>Total consolidado dos produtos consultados.</summary>
        [XmlAttribute("limite_total_consolidado")]
        public virtual CampoOpcional<Decimal> LimiteTotalConsolidado
        {
            get
            {
                return this.limiteTotalConsolidado;
            }
            set
            {
                this.limiteTotalConsolidado = value;
            }
        }
        #endregion

        #endregion
    }
}
