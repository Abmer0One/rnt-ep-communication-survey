using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RntSurvey.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarIndicadoresEGruposQuestoes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Areas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Codigo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Ativa = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Areas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Indicadores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FormulaCalculo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Indicadores", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    AreaId = table.Column<int>(type: "int", nullable: true),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Usuarios_Areas_AreaId",
                        column: x => x.AreaId,
                        principalTable: "Areas",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Inqueritos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titulo = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    TextoBoasVindas = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TextoEnquadramento = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AreaId = table.Column<int>(type: "int", nullable: false),
                    DataInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataFim = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TokenPublico = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    TemIndicadores = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inqueritos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Inqueritos_Areas_AreaId",
                        column: x => x.AreaId,
                        principalTable: "Areas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Inqueritos_Usuarios_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FichasFisicas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InqueritoId = table.Column<int>(type: "int", nullable: false),
                    CodigoUnico = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AreaId = table.Column<int>(type: "int", nullable: true),
                    QRCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DataGeracao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataPreenchimento = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Preenchida = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FichasFisicas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FichasFisicas_Areas_AreaId",
                        column: x => x.AreaId,
                        principalTable: "Areas",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FichasFisicas_Inqueritos_InqueritoId",
                        column: x => x.InqueritoId,
                        principalTable: "Inqueritos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GruposQuestoes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InqueritoId = table.Column<int>(type: "int", nullable: false),
                    IndicadorId = table.Column<int>(type: "int", nullable: false),
                    Ordem = table.Column<int>(type: "int", nullable: false),
                    TituloPersonalizado = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GruposQuestoes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GruposQuestoes_Indicadores_IndicadorId",
                        column: x => x.IndicadorId,
                        principalTable: "Indicadores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GruposQuestoes_Inqueritos_InqueritoId",
                        column: x => x.InqueritoId,
                        principalTable: "Inqueritos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RespostasInquerito",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InqueritoId = table.Column<int>(type: "int", nullable: false),
                    DataResposta = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FichaFisicaId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RespostasInquerito", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RespostasInquerito_FichasFisicas_FichaFisicaId",
                        column: x => x.FichaFisicaId,
                        principalTable: "FichasFisicas",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RespostasInquerito_Inqueritos_InqueritoId",
                        column: x => x.InqueritoId,
                        principalTable: "Inqueritos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Questoes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InqueritoId = table.Column<int>(type: "int", nullable: false),
                    GrupoQuestoesId = table.Column<int>(type: "int", nullable: true),
                    Texto = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    TipoPergunta = table.Column<int>(type: "int", nullable: false),
                    Ordem = table.Column<int>(type: "int", nullable: false),
                    Obrigatoria = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questoes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Questoes_GruposQuestoes_GrupoQuestoesId",
                        column: x => x.GrupoQuestoesId,
                        principalTable: "GruposQuestoes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Questoes_Inqueritos_InqueritoId",
                        column: x => x.InqueritoId,
                        principalTable: "Inqueritos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConfiguracoesGrafico",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuestaoId = table.Column<int>(type: "int", nullable: false),
                    TipoGrafico = table.Column<int>(type: "int", nullable: false),
                    CorPrimaria = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CorSecundaria = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfiguracoesGrafico", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConfiguracoesGrafico_Questoes_QuestaoId",
                        column: x => x.QuestaoId,
                        principalTable: "Questoes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OpcoesResposta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuestaoId = table.Column<int>(type: "int", nullable: false),
                    Texto = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ValorNumerico = table.Column<int>(type: "int", nullable: true),
                    Ordem = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OpcoesResposta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OpcoesResposta_Questoes_QuestaoId",
                        column: x => x.QuestaoId,
                        principalTable: "Questoes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RespostasDetalhe",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RespostaInqueritoId = table.Column<int>(type: "int", nullable: false),
                    QuestaoId = table.Column<int>(type: "int", nullable: false),
                    ValorTexto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ValorNumerico = table.Column<int>(type: "int", nullable: true),
                    OpcaoRespostaId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RespostasDetalhe", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RespostasDetalhe_OpcoesResposta_OpcaoRespostaId",
                        column: x => x.OpcaoRespostaId,
                        principalTable: "OpcoesResposta",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RespostasDetalhe_Questoes_QuestaoId",
                        column: x => x.QuestaoId,
                        principalTable: "Questoes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RespostasDetalhe_RespostasInquerito_RespostaInqueritoId",
                        column: x => x.RespostaInqueritoId,
                        principalTable: "RespostasInquerito",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Areas_Codigo",
                table: "Areas",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConfiguracoesGrafico_QuestaoId",
                table: "ConfiguracoesGrafico",
                column: "QuestaoId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FichasFisicas_AreaId",
                table: "FichasFisicas",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_FichasFisicas_CodigoUnico",
                table: "FichasFisicas",
                column: "CodigoUnico",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FichasFisicas_InqueritoId",
                table: "FichasFisicas",
                column: "InqueritoId");

            migrationBuilder.CreateIndex(
                name: "IX_GruposQuestoes_IndicadorId",
                table: "GruposQuestoes",
                column: "IndicadorId");

            migrationBuilder.CreateIndex(
                name: "IX_GruposQuestoes_InqueritoId",
                table: "GruposQuestoes",
                column: "InqueritoId");

            migrationBuilder.CreateIndex(
                name: "IX_Inqueritos_AreaId",
                table: "Inqueritos",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_Inqueritos_CreatedBy",
                table: "Inqueritos",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Inqueritos_TokenPublico",
                table: "Inqueritos",
                column: "TokenPublico",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OpcoesResposta_QuestaoId",
                table: "OpcoesResposta",
                column: "QuestaoId");

            migrationBuilder.CreateIndex(
                name: "IX_Questoes_GrupoQuestoesId",
                table: "Questoes",
                column: "GrupoQuestoesId");

            migrationBuilder.CreateIndex(
                name: "IX_Questoes_InqueritoId",
                table: "Questoes",
                column: "InqueritoId");

            migrationBuilder.CreateIndex(
                name: "IX_RespostasDetalhe_OpcaoRespostaId",
                table: "RespostasDetalhe",
                column: "OpcaoRespostaId");

            migrationBuilder.CreateIndex(
                name: "IX_RespostasDetalhe_QuestaoId",
                table: "RespostasDetalhe",
                column: "QuestaoId");

            migrationBuilder.CreateIndex(
                name: "IX_RespostasDetalhe_RespostaInqueritoId",
                table: "RespostasDetalhe",
                column: "RespostaInqueritoId");

            migrationBuilder.CreateIndex(
                name: "IX_RespostasInquerito_FichaFisicaId",
                table: "RespostasInquerito",
                column: "FichaFisicaId",
                unique: true,
                filter: "[FichaFisicaId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RespostasInquerito_InqueritoId",
                table: "RespostasInquerito",
                column: "InqueritoId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_AreaId",
                table: "Usuarios",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Email",
                table: "Usuarios",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Username",
                table: "Usuarios",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConfiguracoesGrafico");

            migrationBuilder.DropTable(
                name: "RespostasDetalhe");

            migrationBuilder.DropTable(
                name: "OpcoesResposta");

            migrationBuilder.DropTable(
                name: "RespostasInquerito");

            migrationBuilder.DropTable(
                name: "Questoes");

            migrationBuilder.DropTable(
                name: "FichasFisicas");

            migrationBuilder.DropTable(
                name: "GruposQuestoes");

            migrationBuilder.DropTable(
                name: "Indicadores");

            migrationBuilder.DropTable(
                name: "Inqueritos");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Areas");
        }
    }
}
