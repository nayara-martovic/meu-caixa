using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CashBox.Repository.Migrations;

/// <inheritdoc />
public partial class _20261227195104_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "bank",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                name = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                is_active = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_bank", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "category",
            columns: table => new
            {
                id = table.Column<string>(type: "TEXT", maxLength: 15, nullable: false),
                name = table.Column<string>(type: "TEXT", maxLength: 15, nullable: false),
                notes = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_category", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "credit_card",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                name = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                credit_limit_cents = table.Column<long>(type: "INTEGER", nullable: false),
                monthly_spending_goal_cents = table.Column<long>(type: "INTEGER", nullable: true),
                closing_day = table.Column<int>(type: "INTEGER", nullable: false),
                due_day = table.Column<int>(type: "INTEGER", nullable: false),
                is_active = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_credit_card", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "investment",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                name = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                type = table.Column<string>(type: "TEXT", nullable: false),
                institution = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                current_value_cents = table.Column<long>(type: "INTEGER", nullable: false),
                updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_investment", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "income",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                description = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                original_amount_cents = table.Column<long>(type: "INTEGER", nullable: false),
                discount_cents = table.Column<long>(type: "INTEGER", nullable: false, defaultValue: 0L),
                final_amount_cents = table.Column<long>(type: "INTEGER", nullable: false, computedColumnSql: "\"original_amount_cents\" - \"discount_cents\""),
                date = table.Column<DateOnly>(type: "TEXT", nullable: false),
                is_received = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                bank_id = table.Column<int>(type: "INTEGER", nullable: true),
                notes = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_income", x => x.id);
                table.ForeignKey(
                    name: "fk_income_bank_bank_id",
                    column: x => x.bank_id,
                    principalTable: "bank",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "recurring_expense",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                description = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                type = table.Column<string>(type: "TEXT", nullable: false),
                is_variable_amount = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                start_date = table.Column<DateOnly>(type: "TEXT", nullable: false),
                end_date = table.Column<DateOnly>(type: "TEXT", nullable: true),
                billing_day = table.Column<int>(type: "INTEGER", nullable: false),
                payment_method = table.Column<string>(type: "TEXT", nullable: false),
                installment_count = table.Column<int>(type: "INTEGER", nullable: true),
                installment_amount_cents = table.Column<long>(type: "INTEGER", nullable: true),
                amount_cents = table.Column<long>(type: "INTEGER", nullable: false),
                category_id = table.Column<string>(type: "TEXT", nullable: false),
                credit_card_id = table.Column<int>(type: "INTEGER", nullable: true),
                bank_id = table.Column<int>(type: "INTEGER", nullable: true),
                is_active = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_recurring_expense", x => x.id);
                table.ForeignKey(
                    name: "fk_recurring_expense_bank_bank_id",
                    column: x => x.bank_id,
                    principalTable: "bank",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_recurring_expense_category_category_id",
                    column: x => x.category_id,
                    principalTable: "category",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_recurring_expense_credit_card_credit_card_id",
                    column: x => x.credit_card_id,
                    principalTable: "credit_card",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "investment_transaction",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                investment_id = table.Column<int>(type: "INTEGER", nullable: false),
                type = table.Column<string>(type: "TEXT", nullable: false),
                amount_cents = table.Column<long>(type: "INTEGER", nullable: false),
                date = table.Column<DateOnly>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_investment_transaction", x => x.id);
                table.ForeignKey(
                    name: "fk_investment_transaction_investment_investment_id",
                    column: x => x.investment_id,
                    principalTable: "investment",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "credit_card_transaction",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                credit_card_id = table.Column<int>(type: "INTEGER", nullable: false),
                category_id = table.Column<string>(type: "TEXT", nullable: false),
                description = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                date = table.Column<DateOnly>(type: "TEXT", nullable: false),
                original_amount_cents = table.Column<long>(type: "INTEGER", nullable: false),
                discount_cents = table.Column<long>(type: "INTEGER", nullable: false, defaultValue: 0L),
                final_amount_cents = table.Column<long>(type: "INTEGER", nullable: false, computedColumnSql: "\"original_amount_cents\" - \"discount_cents\""),
                statement_month = table.Column<string>(type: "TEXT", maxLength: 7, nullable: false),
                recurring_expense_id = table.Column<int>(type: "INTEGER", nullable: true),
                occurrence_number = table.Column<int>(type: "INTEGER", nullable: true),
                notes = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_credit_card_transaction", x => x.id);
                table.ForeignKey(
                    name: "fk_credit_card_transaction_category_category_id",
                    column: x => x.category_id,
                    principalTable: "category",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_credit_card_transaction_credit_card_credit_card_id",
                    column: x => x.credit_card_id,
                    principalTable: "credit_card",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_credit_card_transaction_recurring_expenses_recurring_expense_id",
                    column: x => x.recurring_expense_id,
                    principalTable: "recurring_expense",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "expense",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                description = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                original_amount_cents = table.Column<long>(type: "INTEGER", nullable: false),
                discount_cents = table.Column<long>(type: "INTEGER", nullable: false, defaultValue: 0L),
                final_amount_cents = table.Column<long>(type: "INTEGER", nullable: false, computedColumnSql: "\"original_amount_cents\" - \"discount_cents\""),
                date = table.Column<DateOnly>(type: "TEXT", nullable: false),
                is_paid = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                payment_method = table.Column<string>(type: "TEXT", nullable: false),
                category_id = table.Column<string>(type: "TEXT", nullable: false),
                bank_id = table.Column<int>(type: "INTEGER", nullable: true),
                credit_card_id = table.Column<int>(type: "INTEGER", nullable: true),
                statement_month = table.Column<string>(type: "TEXT", maxLength: 7, nullable: true),
                recurring_expense_id = table.Column<int>(type: "INTEGER", nullable: true),
                occurrence_number = table.Column<int>(type: "INTEGER", nullable: true),
                notes = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_expense", x => x.id);
                table.ForeignKey(
                    name: "fk_expense_bank_bank_id",
                    column: x => x.bank_id,
                    principalTable: "bank",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_expense_category_category_id",
                    column: x => x.category_id,
                    principalTable: "category",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_expense_credit_card_credit_card_id",
                    column: x => x.credit_card_id,
                    principalTable: "credit_card",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_expense_recurring_expenses_recurring_expense_id",
                    column: x => x.recurring_expense_id,
                    principalTable: "recurring_expense",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.InsertData(
            table: "category",
            columns: new[] { "id", "name", "notes" },
            values: new object[] { "cartao-fatura", "Cartão Fatura", null });

        migrationBuilder.CreateIndex(
            name: "ix_bank_name",
            table: "bank",
            column: "name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_category_name",
            table: "category",
            column: "name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_credit_card_transaction_category_id",
            table: "credit_card_transaction",
            column: "category_id");

        migrationBuilder.CreateIndex(
            name: "ix_credit_card_transaction_credit_card_id",
            table: "credit_card_transaction",
            column: "credit_card_id");

        migrationBuilder.CreateIndex(
            name: "ix_credit_card_transaction_recurring_expense_id_occurrence_number",
            table: "credit_card_transaction",
            columns: new[] { "recurring_expense_id", "occurrence_number" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_expense_bank_id",
            table: "expense",
            column: "bank_id");

        migrationBuilder.CreateIndex(
            name: "ix_expense_category_id",
            table: "expense",
            column: "category_id");

        migrationBuilder.CreateIndex(
            name: "ix_expense_credit_card_id",
            table: "expense",
            column: "credit_card_id");

        migrationBuilder.CreateIndex(
            name: "ix_expense_recurring_expense_id_occurrence_number",
            table: "expense",
            columns: new[] { "recurring_expense_id", "occurrence_number" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_income_bank_id",
            table: "income",
            column: "bank_id");

        migrationBuilder.CreateIndex(
            name: "ix_investment_transaction_investment_id",
            table: "investment_transaction",
            column: "investment_id");

        migrationBuilder.CreateIndex(
            name: "ix_recurring_expense_bank_id",
            table: "recurring_expense",
            column: "bank_id");

        migrationBuilder.CreateIndex(
            name: "ix_recurring_expense_category_id",
            table: "recurring_expense",
            column: "category_id");

        migrationBuilder.CreateIndex(
            name: "ix_recurring_expense_credit_card_id",
            table: "recurring_expense",
            column: "credit_card_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "credit_card_transaction");

        migrationBuilder.DropTable(
            name: "expense");

        migrationBuilder.DropTable(
            name: "income");

        migrationBuilder.DropTable(
            name: "investment_transaction");

        migrationBuilder.DropTable(
            name: "recurring_expense");

        migrationBuilder.DropTable(
            name: "investment");

        migrationBuilder.DropTable(
            name: "bank");

        migrationBuilder.DropTable(
            name: "category");

        migrationBuilder.DropTable(
            name: "credit_card");
    }
}
