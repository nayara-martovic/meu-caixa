using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CashBox.Repository.Migrations;

/// <inheritdoc />
public partial class _20261229203441_AddNormalizedDescriptionToRecurringExpense : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "normalized_description",
            table: "recurring_expense",
            type: "TEXT",
            maxLength: 120,
            nullable: false,
            defaultValue: "");

        migrationBuilder.CreateIndex(
            name: "ix_recurring_expense_description",
            table: "recurring_expense",
            column: "description",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_recurring_expense_normalized_description",
            table: "recurring_expense",
            column: "normalized_description");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "ix_recurring_expense_description",
            table: "recurring_expense");

        migrationBuilder.DropIndex(
            name: "ix_recurring_expense_normalized_description",
            table: "recurring_expense");

        migrationBuilder.DropColumn(
            name: "normalized_description",
            table: "recurring_expense");
    }
}
