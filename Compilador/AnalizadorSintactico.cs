using System;
using System.Collections.Generic;
using System.Linq;

namespace Compilador.UI.CORE
{
    public class AnalizadorSintactico
    {
        private List<Token> _tokens;
        private int _posicionActual;
        private Token _tokenActual;

        public List<string> Errores = new List<string>();

        // TOKENS CONSTANTES (Según la actividad)
        private const int TKN_ID = 101;
        private const int TKN_PROGRAM = 102;
        private const int TKN_VAR = 103;
        private const int TKN_PROCEDURE = 104; // Añadido
        private const int TKN_BEGIN = 105;
        private const int TKN_END = 106;
        private const int TKN_INT = 107;
        private const int TKN_FLOAT = 108;
        private const int TKN_COMENTARIO = 400;

        public void Parse(List<Token> tokensTotales)
        {
            // Filtrar comentarios antes de iniciar
            _tokens = tokensTotales.Where(t => int.Parse(t.Tipo) != TKN_COMENTARIO).ToList();
            _posicionActual = 0;
            Errores.Clear();

            Avanzar();
            ParserPrograma(); // Punto de entrada oficial

            if (_tokenActual != null)
                ReportarError("Se encontraron tokens después del fin del programa");
        }

        private void Avanzar()
        {
            if (_posicionActual < _tokens.Count)
            {
                _tokenActual = _tokens[_posicionActual];
                _posicionActual++;
            }
            else { _tokenActual = null; }
        }

        private void MatchTipo(int tipoEsperado, string mensajeError)
        {
            if (_tokenActual != null && int.Parse(_tokenActual.Tipo) == tipoEsperado)
                Avanzar();
            else
                ReportarError(mensajeError);
        }

        private void MatchLexema(string lexemaEsperado, string mensajeError)
        {
            if (_tokenActual != null && _tokenActual.Lexema.ToUpper() == lexemaEsperado.ToUpper())
                Avanzar();
            else
                ReportarError(mensajeError);
        }

        private bool CheckLexema(string lexemaEsperado)
        {
            return _tokenActual != null && _tokenActual.Lexema.ToUpper() == lexemaEsperado.ToUpper();
        }

        private void ReportarError(string mensaje)
        {
            string info = _tokenActual != null ? $"'{_tokenActual.Lexema}' (Línea {_tokenActual.Linea})" : "Fin de archivo";
            Errores.Add($"[Error Sintáctico]: {mensaje}. Encontrado: {info}");
        }

        // --- PRODUCCIONES DE LA GRAMÁTICA (Según Actividad 14.pdf) ---

        private void ParserPrograma()
        {
            MatchTipo(TKN_PROGRAM, "Se esperaba 'PROGRAM'"); 
            MatchTipo(TKN_ID, "Se esperaba identificador del programa"); 
            MatchLexema(";", "Falta ';' después del identificador"); 
            
            ParserBloque();
            
            MatchLexema(".", "Falta '.' al finalizar el programa");
        }

        private void ParserBloque()
        {
            // Opcional: Sección de variables[cite: 1]
            if (_tokenActual != null && int.Parse(_tokenActual.Tipo) == TKN_VAR)
            {
                ParserDeclaracionesVariables(); 
            }

            // Opcional: Procedimientos[cite: 1]
            while (_tokenActual != null && int.Parse(_tokenActual.Tipo) == TKN_PROCEDURE)
            {
                ParserDeclaracionProcedimiento();
            }

            MatchTipo(TKN_BEGIN, "Se esperaba 'BEGIN'"); 
            ParserInstrucciones(); 
            MatchTipo(TKN_END, "Se esperaba 'END'");
        }

        private void ParserDeclaracionesVariables()
        {
            MatchTipo(TKN_VAR, "Se esperaba 'VAR'"); 
            while (_tokenActual != null && int.Parse(_tokenActual.Tipo) == TKN_ID)
            {
                MatchTipo(TKN_ID, "Se esperaba identificador de variable"); 
                while (CheckLexema(","))
                {
                    Avanzar();
                    MatchTipo(TKN_ID, "Se esperaba ID después de ','");
                }
                MatchLexema(":", "Falta ':'"); 
                ParserTipo(); 
                MatchLexema(";", "Falta ';'"); 
            }
        }

        private void ParserTipo()
        {
            if (_tokenActual != null && (int.Parse(_tokenActual.Tipo) == TKN_INT || int.Parse(_tokenActual.Tipo) == TKN_FLOAT))
                Avanzar();
            else
                ReportarError("Se esperaba un tipo de dato (INTEGER o REAL)");
        }

        private void ParserDeclaracionProcedimiento()
        {
            MatchTipo(TKN_PROCEDURE, "Se esperaba 'PROCEDURE'"); 
            MatchTipo(TKN_ID, "Se esperaba nombre del procedimiento"); 
            MatchLexema(";", "Falta ';'"); 
            ParserBloque(); 
            MatchLexema(";", "Falta ';' tras el bloque del procedimiento"); 
        }

        private void ParserInstrucciones()
        {
            while (_tokenActual != null && int.Parse(_tokenActual.Tipo) != TKN_END)
            {
                ParserInstruccion(); 
            }
        }

        private void ParserInstruccion()
        {
            if (int.Parse(_tokenActual.Tipo) == TKN_ID)
                ParserAsignacion();
            else if (CheckLexema("BEGIN"))
                ParserBloque();
            else
            {
                ReportarError("Instrucción no reconocida");
                Avanzar();
            }
        }

        private void ParserAsignacion()
        {
            MatchTipo(TKN_ID, "Se esperaba identificador");
            MatchLexema(":=", "Se esperaba ':='");
            ParserExpresion(); 
            MatchLexema(";", "Falta ';'");
        }

        private void ParserExpresion()
        {
            ParserTermino();
            while (CheckLexema("+") || CheckLexema("-"))
            {
                Avanzar();
                ParserTermino();
            }
        }

        private void ParserTermino()
        {
            ParserFactor();
            while (CheckLexema("*") || CheckLexema("/"))
            {
                Avanzar();
                ParserFactor(); 
            }
        }

        private void ParserFactor()
        {
            if (_tokenActual == null) return;

            if (int.Parse(_tokenActual.Tipo) == TKN_ID)
                Avanzar();
            else if (CheckLexema("("))
            {
                Avanzar();
                ParserExpresion(); 
                MatchLexema(")", "Falta ')'");
            }
            else
            {
                ReportarError("Factor no válido");
                Avanzar();
            }
        }
    }
}