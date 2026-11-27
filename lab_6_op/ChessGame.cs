using System;
using System.Collections.Generic;
using System.Text;

namespace lab_6_op
{
    /// <summary>
    /// Класс, содержащий реализацию шахматной игры.
    /// </summary>
    using System;

    namespace lab_6_op
    {
        public class ChessGame
        {
            public char[,] Pole { get; private set; }
            public bool IsWhiteTurn { get; private set; }
            public bool IsGameOver { get; private set; }

            public ChessGame()
            {
                ResetGame();
            }

            public void ResetGame()
            {
                Pole = new char[,]
                {
                { 'r', 'n', 'b', 'q', 'k', 'b', 'n', 'r'},
                { 'p', 'p', 'p', 'p', 'p', 'p', 'p', 'p'},
                { '.', '.', '.', '.', '.', '.', '.', '.'},
                { '.', '.', '.', '.', '.', '.', '.', '.'},
                { '.', '.', '.', '.', '.', '.', '.', '.'},
                { '.', '.', '.', '.', '.', '.', '.', '.'},
                { 'P', 'P', 'P', 'P', 'P', 'P', 'P', 'P'},
                { 'R', 'N', 'B', 'Q', 'K', 'B', 'N', 'R'}
                };
                IsWhiteTurn = true;
                IsGameOver = false;
            }

            public bool IsOwnFigure(int row, int col)
            {
                char fig = Pole[row, col];
                return fig != '.' && char.IsUpper(fig) == IsWhiteTurn;
            }

            public string MakeMove(int startRow, int startCol, int endRow, int endCol, out bool needPawnPromotion)
            {
                needPawnPromotion = false;

                if (IsGameOver)
                    return "Игра уже окончена!";

                if (!IsMoveLegal(startRow, startCol, endRow, endCol, Pole))
                    return "Невозможный ход!";

                // Двигаем фигуру
                char temp = Pole[startRow, startCol];
                Pole[endRow, endCol] = temp;
                Pole[startRow, startCol] = '.';

                // Проверка превращения пешки
                if ((Pole[endRow, endCol] == 'P' && endRow == 0) || (Pole[endRow, endCol] == 'p' && endRow == 7))
                {
                    needPawnPromotion = true;
                }

                // Передача хода
                IsWhiteTurn = !IsWhiteTurn;

                // Проверка статуса игры после хода
                return GetGameStatus();
            }
            public void PromotePawn(int row, int col, char newFigure)
            {
                Pole[row, col] = IsWhiteTurn ? char.ToLower(newFigure) : char.ToUpper(newFigure);
            }

            public string GetGameStatus()
            {
                bool check = IsKingInCheck(IsWhiteTurn, Pole);
                bool hasMoves = HasAnyLegalMoves(IsWhiteTurn, Pole);

                if (check && !hasMoves)
                {
                    IsGameOver = true;
                    return IsWhiteTurn ? "Мат! Чёрные победили." : "Мат! Белые победили.";
                }

                if (!check && !hasMoves)
                {
                    IsGameOver = true;
                    return "Пат! Ничья.";
                }

                string turnText = IsWhiteTurn ? "Ход Белых" : "Ход Чёрных";
                if (check)
                {
                    turnText += IsWhiteTurn ? " (ШАХ белому королю!)" : " (ШАХ чёрному королю!)";
                }
                return turnText;
            }

            public string GetFigureSymbol(char simvol)
            {
                switch (simvol)
                {
                    case 'P': return "\u2659";
                    case 'R': return "\u2656";
                    case 'N': return "\u2658";
                    case 'B': return "\u2657";
                    case 'Q': return "\u2655";
                    case 'K': return "\u2654";
                    case 'p': return "\u265F\uFE0E";
                    case 'r': return "\u265C";
                    case 'n': return "\u265E";
                    case 'b': return "\u265D";
                    case 'q': return "\u265B";
                    case 'k': return "\u265A";

                    default: return "";
                }
            }



            private static bool CanFigureMove(int startRow, int startCol, int endRow, int endCol, char[,] pole)
            {
                char figure = pole[startRow, startCol]; // figure - выбраная с консоли
                char lowerFigure = char.ToLower(figure); // приведёная к нижнему рег

                int deltaRow = Math.Abs(endRow - startRow); // разница строк
                int deltaCol = Math.Abs(endCol - startCol); // разница столбов


                if (pole[endRow, endCol] != '.')
                {
                    if (char.IsUpper(figure) == char.IsUpper(pole[endRow, endCol]))
                    {
                        return false;
                    }
                }

                if (figure == 'p')
                {
                    if (startRow + 1 == endRow && startCol == endCol && pole[endRow, endCol] == '.')
                    {
                        return true;
                    }
                    if (startRow + 2 == endRow && startCol == endCol && startRow == 1 && pole[endRow, endCol] == '.' && pole[startRow + 1, startCol] == '.')
                    {
                        return true;
                    }
                    if (startRow + 1 == endRow && deltaCol == 1 && char.IsUpper(pole[endRow, endCol]))
                    {
                        return true;
                    }
                }

                if (figure == 'P')
                {
                    if (startRow - 1 == endRow && startCol == endCol && pole[endRow, endCol] == '.')
                    {
                        return true;
                    }
                    if (startRow - 2 == endRow && startCol == endCol && startRow == 6 && pole[endRow, endCol] == '.' && pole[startRow - 1, startCol] == '.')
                    {
                        return true;
                    }
                    if (startRow - 1 == endRow && deltaCol == 1 && char.IsLower(pole[endRow, endCol]) && pole[endRow, endCol] != '.')
                    {
                        return true;
                    }
                }

                if (lowerFigure == 'r')
                {
                    if (startRow == endRow || startCol == endCol)
                    {
                        return IsPathClear(startRow, startCol, endRow, endCol, pole);
                    }
                }

                if (lowerFigure == 'n')
                {
                    return ((deltaRow == 2 && deltaCol == 1) || (deltaRow == 1 && deltaCol == 2));
                }

                if (lowerFigure == 'b')
                {
                    if (deltaRow == deltaCol)
                    {
                        return IsPathClear(startRow, startCol, endRow, endCol, pole);
                    }
                }

                if (lowerFigure == 'q')
                {
                    if ((startRow == endRow || startCol == endCol) || (deltaRow == deltaCol))
                    {
                        return IsPathClear(startRow, startCol, endRow, endCol, pole);
                    }
                }

                if (lowerFigure == 'k')
                {
                    return (deltaRow <= 1 && deltaCol <= 1);
                }

                return false;
            } //+
            private static bool IsPathClear(int startRow, int startCol, int endRow, int endCol, char[,] pole)
            {
                int stepRow = Math.Sign(endRow - startRow); // +1 или -1 взависимости от ход вверх или вниз
                int stepCol = Math.Sign(endCol - startCol); // +1 или -1 взависимости от ход вправо или влево
                int currentRow = startRow + stepRow; // тек поз
                int currentCol = startCol + stepCol; // ^

                while (currentRow != endRow || currentCol != endCol)
                {
                    if (pole[currentRow, currentCol] != '.')
                    {
                        return false;
                    }
                    currentRow += stepRow;
                    currentCol += stepCol;
                }
                return true;
            } //+

            private static bool IsMoveLegal(int startRow, int startCol, int endRow, int endCol, char[,] pole)
            {
                if (!CanFigureMove(startRow, startCol, endRow, endCol, pole))
                {
                    return false;
                }
                char startPosMem = pole[startRow, startCol]; // сохраняем в памяти
                char endPosMem = pole[endRow, endCol]; // ^


                bool isWhite = char.IsUpper(startPosMem); // чья фиг


                pole[endRow, endCol] = startPosMem; // двигаем
                pole[startRow, startCol] = '.';

                bool kingInCheck = IsKingInCheck(isWhite, pole); // проверка на шах после хода

                pole[startRow, startCol] = startPosMem;
                pole[endRow, endCol] = endPosMem; // возврат изнач знач

                return !kingInCheck;
            } //+

            private static bool IsKingInCheck(bool checkWhite, char[,] pole)
            {
                int kingRow = -1, kingCol = -1;
                char targetKing;

                if (checkWhite) // какого короля ищем
                {
                    targetKing = 'K';
                }
                else
                {
                    targetKing = 'k';
                }

                for (int r = 0; r < 8; r++) // ищем короля и запоминаем корды
                {
                    for (int c = 0; c < 8; c++)
                    {
                        if (pole[r, c] == targetKing)
                        {
                            kingRow = r;
                            kingCol = c;
                            r = 100;
                            c = 100;
                        }
                    }
                }

                if (kingRow == -1) // если не нашёлся кароль (только если его нет в заданом поле(NewTable) )
                {
                    return false;
                }

                for (int r = 0; r < 8; r++)
                {
                    for (int c = 0; c < 8; c++) // перебор всех клеток
                    {
                        char fig = pole[r, c]; // фигуру из клетки r и c в перемен 
                        if (fig != '.') //только символы не .
                        {
                            bool isEnemy;
                            if (checkWhite) // определяем  кто враг
                            {
                                isEnemy = char.IsLower(fig);
                            }
                            else
                            {
                                isEnemy = char.IsUpper(fig);
                            }

                            if (isEnemy && CanFigureMove(r, c, kingRow, kingCol, pole)) // если враг и может сходить на клетку с королём то шах
                            {
                                return true;
                            }
                        }
                    }
                }
                return false;
            } //+

            private static bool HasAnyLegalMoves(bool isWhiteTurn, char[,] pole)
            {
                for (int r = 0; r < 8; r++)
                {
                    for (int c = 0; c < 8; c++) // перебо клеток
                    {
                        char fig = pole[r, c];
                        if (fig != '.' && char.IsUpper(fig) == isWhiteTurn) //если не . и фигура чей ход
                        {
                            for (int targetR = 0; targetR < 8; targetR++)
                            {

                                for (int targetC = 0; targetC < 8; targetC++) // перебор целей
                                {

                                    if (pole[targetR, targetC] == '.' || char.IsUpper(pole[targetR, targetC]) != isWhiteTurn) // если цель . или не своя
                                    {
                                        if (IsMoveLegal(r, c, targetR, targetC, pole)) // фод легален?
                                        {
                                            return true;
                                        }
                                    }

                                }

                            }
                        }
                    }
                }
                return false;
            } //+
        }
    }


}
