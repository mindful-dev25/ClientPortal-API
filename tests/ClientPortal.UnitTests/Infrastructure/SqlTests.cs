using System.Data;
using ClientPortal.Application.Common.Exceptions;
using ClientPortal.Application.Common.Paging;
using ClientPortal.Infrastructure.Sql;
using Microsoft.Data.SqlClient;

namespace ClientPortal.UnitTests.Infrastructure;

public sealed class SqlTests
{
    [Fact]
    public void Null_and_empty_values_are_left_out_so_procedure_defaults_apply()
    {
        var parameters = new SqlParameters()
            .AddInt("@client_id", 7)
            .AddInt("@missing_int", null)
            .AddString("@name", "abc", size: 100)
            .AddString("@empty", string.Empty)
            .AddString("@null", null)
            .AddDate("@date", null)
            .AddBool("@flag", false)
            .AddDecimal("@value", 1.5m)
            .ToList();

        Assert.Equal(new[] { "@client_id", "@name", "@flag", "@value" }, parameters.Select(p => p.ParameterName));
        Assert.Equal(SqlDbType.Int, parameters[0].SqlDbType);
        Assert.Equal(7, parameters[0].Value);
        Assert.Equal(SqlDbType.VarChar, parameters[1].SqlDbType);
        Assert.Equal(100, parameters[1].Size);
        Assert.False((bool)parameters[2].Value);
    }

    [Fact]
    public void Paging_parameters_use_the_grid_procedure_names()
    {
        var parameters = new SqlParameters().AddPaging(new PageRequest(2, 25, "status", "asc")).ToDictionary(p => p.ParameterName, p => p.Value);

        Assert.Equal(2, parameters["@page_number"]);
        Assert.Equal(25, parameters["@page_size"]);
        Assert.Equal("status", parameters["@sort_by"]);
        Assert.Equal("asc", parameters["@sort_direction"]);
    }

    [Fact]
    public void Paging_without_sort_leaves_the_sort_parameters_out()
    {
        var names = new SqlParameters().AddPaging(new PageRequest(1, 10)).Select(p => p.ParameterName);

        Assert.Equal(new[] { "@page_number", "@page_size" }, names);
    }

    [Fact]
    public void Json_chunks_are_joined_in_order_and_nulls_skipped()
    {
        Assert.Equal("[{\"a\":1},{\"a\":2}]", JsonResult.Concatenate(new[] { "[{\"a\":1}", null, ",{\"a\":2}]" }));
        Assert.Equal(string.Empty, JsonResult.Concatenate(Array.Empty<string>()));
    }

    [Fact]
    public void Standard_outputs_have_the_legacy_names_types_and_sizes()
    {
        var outputs = StoredProcedureErrors.CreateOutputParameters().ToList();

        Assert.All(outputs, p => Assert.Equal(ParameterDirection.Output, p.Direction));
        Assert.Equal(
            new[] { "@O_NewId", "@O_ErrorNumber", "@O_ErrorSeverity", "@O_ErrorState", "@O_ErrorLine", "@O_ErrorMessage" },
            outputs.Select(p => p.ParameterName));
        Assert.Equal((SqlDbType.VarChar, 64), (outputs[0].SqlDbType, outputs[0].Size));
        Assert.Equal((SqlDbType.NVarChar, 2048), (outputs[5].SqlDbType, outputs[5].Size));
    }

    [Fact]
    public void Outputs_are_read_with_DBNull_as_null()
    {
        var command = new SqlCommand();
        foreach (var parameter in StoredProcedureErrors.CreateOutputParameters())
        {
            parameter.Value = DBNull.Value;
            command.Parameters.Add(parameter);
        }

        command.Parameters["@O_NewId"].Value = "42";

        Assert.Equal(new StoredProcedureOutputs("42", null, null), StoredProcedureErrors.Read(command.Parameters));
    }

    [Fact]
    public void No_error_message_means_success()
    {
        StoredProcedureErrors.ThrowIfFailed("dbo.p", new StoredProcedureOutputs("1", 0, null));
        StoredProcedureErrors.ThrowIfFailed("dbo.p", new StoredProcedureOutputs("1", 0, string.Empty));
    }

    [Theory]
    [InlineData("ASN 12 does not exist.")]
    [InlineData("Item NOT FOUND for client")]
    public void Not_found_messages_become_NotFoundException(string message)
    {
        var ex = Assert.Throws<NotFoundException>(() =>
            StoredProcedureErrors.ThrowIfFailed("dbo.p", new StoredProcedureOutputs(null, 50000, message)));

        Assert.Equal(message, ex.Message);
    }

    [Fact]
    public void Other_messages_become_StoredProcedureException_with_the_procedure_name()
    {
        var ex = Assert.Throws<StoredProcedureException>(() =>
            StoredProcedureErrors.ThrowIfFailed("dbo.p_portal_asn_create_update", new StoredProcedureOutputs(null, 2627, "Violation of PRIMARY KEY")));

        Assert.Equal("dbo.p_portal_asn_create_update", ex.Procedure);
        Assert.Equal(2627, ex.ErrorNumber);
        Assert.Contains("Violation of PRIMARY KEY", ex.Message);
    }
}
