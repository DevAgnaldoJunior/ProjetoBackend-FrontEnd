using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BancoDigital.Migrations
{
    /// <inheritdoc />
    public partial class CriandoBancoDigital : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "clientes",
                columns: table => new
                {
                    id_cliente = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nome = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cpf = table.Column<string>(type: "char(11)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_nascimento = table.Column<DateTime>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clientes", x => x.id_cliente);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "contas",
                columns: table => new
                {
                    id_conta = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_cliente = table.Column<int>(type: "int", nullable: false),
                    saldo = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: false, defaultValue: 0m),
                    data_abertura = table.Column<DateTime>(type: "date", nullable: false),
                    tipo_conta = table.Column<string>(type: "enum('CORRENTE','POUPANCA','EMPRESARIAL')", maxLength: 13, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contas", x => x.id_conta);
                    table.CheckConstraint("chk_contas_saldo", "saldo >= 0");
                    table.ForeignKey(
                        name: "FK_contas_clientes_id_cliente",
                        column: x => x.id_cliente,
                        principalTable: "clientes",
                        principalColumn: "id_cliente",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "emprestimos",
                columns: table => new
                {
                    id_emprestimo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_cliente = table.Column<int>(type: "int", nullable: false),
                    valor_solicitado = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: false),
                    taxa_juros_mensal = table.Column<decimal>(type: "decimal(6,3)", precision: 6, scale: 3, nullable: false),
                    quantidade_parcelas = table.Column<ushort>(type: "smallint unsigned", nullable: false),
                    data_solicitacao = table.Column<DateTime>(type: "date", nullable: false),
                    status_emprestimo = table.Column<string>(type: "enum('SOLICITADO','APROVADO','REJEITADO','QUITADO')", nullable: false, defaultValue: "SOLICITADO")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_emprestimos", x => x.id_emprestimo);
                    table.CheckConstraint("chk_emprestimos_juros", "taxa_juros_mensal >= 0");
                    table.CheckConstraint("chk_emprestimos_parcelas", "quantidade_parcelas > 0");
                    table.CheckConstraint("chk_emprestimos_valor", "valor_solicitado > 0");
                    table.ForeignKey(
                        name: "FK_emprestimos_clientes_id_cliente",
                        column: x => x.id_cliente,
                        principalTable: "clientes",
                        principalColumn: "id_cliente",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "cartoes",
                columns: table => new
                {
                    id_cartao = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_conta = table.Column<int>(type: "int", nullable: false),
                    numero = table.Column<string>(type: "char(16)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    via = table.Column<ushort>(type: "smallint unsigned", nullable: false, defaultValue: (ushort)1),
                    status_cartao = table.Column<string>(type: "enum('ATIVO','BLOQUEADO','CANCELADO')", nullable: false, defaultValue: "ATIVO")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    limite = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: false, defaultValue: 0m)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cartoes", x => x.id_cartao);
                    table.CheckConstraint("chk_cartoes_limite", "limite >= 0");
                    table.CheckConstraint("chk_cartoes_via", "via > 0");
                    table.ForeignKey(
                        name: "FK_cartoes_contas_id_conta",
                        column: x => x.id_conta,
                        principalTable: "contas",
                        principalColumn: "id_conta",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "transacoes",
                columns: table => new
                {
                    id_transacao = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_conta = table.Column<int>(type: "int", nullable: false),
                    tipo_transacao = table.Column<string>(type: "enum('DEPOSITO','SAQUE','TRANSFERENCIA')", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    valor = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: false),
                    data_transacao = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    descricao = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_transacoes", x => x.id_transacao);
                    table.CheckConstraint("chk_transacoes_valor", "valor > 0");
                    table.ForeignKey(
                        name: "FK_transacoes_contas_id_conta",
                        column: x => x.id_conta,
                        principalTable: "contas",
                        principalColumn: "id_conta",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_cartoes_id_conta",
                table: "cartoes",
                column: "id_conta");

            migrationBuilder.CreateIndex(
                name: "IX_cartoes_numero",
                table: "cartoes",
                column: "numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_clientes_cpf",
                table: "clientes",
                column: "cpf",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_contas_id_cliente",
                table: "contas",
                column: "id_cliente");

            migrationBuilder.CreateIndex(
                name: "IX_emprestimos_id_cliente",
                table: "emprestimos",
                column: "id_cliente");

            migrationBuilder.CreateIndex(
                name: "IX_transacoes_id_conta",
                table: "transacoes",
                column: "id_conta");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cartoes");

            migrationBuilder.DropTable(
                name: "emprestimos");

            migrationBuilder.DropTable(
                name: "transacoes");

            migrationBuilder.DropTable(
                name: "contas");

            migrationBuilder.DropTable(
                name: "clientes");
        }
    }
}
