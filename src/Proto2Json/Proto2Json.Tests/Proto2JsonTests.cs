using Microsoft.Extensions.DependencyInjection;
using Proto2Json.IOC;
using System.Reflection;

namespace Proto2Json.Tests;

public class Proto2JsonTests
{
    private readonly IProto2Json _sut;
    public Proto2JsonTests()
    {
        var services = new ServiceCollection();
        services.RegisterProto2Json();
        var provider = services.BuildServiceProvider();

        _sut = provider.GetRequiredService<IProto2Json>();
    }

    [Fact]
    public void CompileProto_Should_Return_Valid_Assembly_With_Single_Message()
    {
        // Arrange
        var protoContent = @"
            syntax = ""proto3"";
            package test;
            
            message Person {
                string name = 1;
                int32 age = 2;
            }
        ";

        // Act
        var result = _sut.CompileProto(new[] { protoContent });

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.DynamicAssemblyName);
        Assert.NotNull(result.Types);
        Assert.NotNull(result.MessageNames);
        Assert.NotNull(result.AssemblyLoadContext);

        // Verify that the assembly contains the expected type
        var personType = result.Types.FirstOrDefault(t => t.Name == "Person");
        Assert.NotNull(personType);
    }

    [Fact]
    public void CompileProto_Should_Handle_Multiple_Message_Types()
    {
        // Arrange
        var protoContent = @"
            syntax = ""proto3"";
            package test;
            
            message Person {
                string name = 1;
                int32 age = 2;
            }
            
            message Address {
                string street = 1;
                string city = 2;
            }
            
            message Contact {
                Person person = 1;
                Address address = 2;
            }
        ";

        // Act
        var result = _sut.CompileProto(new[] { protoContent });

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.DynamicAssemblyName);
        Assert.NotNull(result.Types);
        Assert.NotNull(result.MessageNames);

        // Verify multiple types are created
        var personType = result.Types.FirstOrDefault(t => t.Name == "Person");
        var addressType = result.Types.FirstOrDefault(t => t.Name == "Address");
        var contactType = result.Types.FirstOrDefault(t => t.Name == "Contact");

        Assert.NotNull(personType);
        Assert.NotNull(addressType);
        Assert.NotNull(contactType);
    }

    [Fact]
    public void CompileProto_Should_Handle_Nested_Message_Structure()
    {
        // Arrange
        var protoContent = @"
            syntax = ""proto3"";
            package test;
            
            message OuterMessage {
                string outer_field = 1;
                
                message InnerMessage {
                    string inner_field = 1;
                    int32 inner_value = 2;
                }
                
                InnerMessage inner = 2;
                
                message NestedMessage {
                    string nested_field = 1;
                    
                    message DeeplyNested {
                        string deep_field = 1;
                        bool deep_flag = 2;
                    }
                    
                    DeeplyNested deep = 2;
                }
                
                NestedMessage nested = 3;
            }
        ";

        // Act
        var result = _sut.CompileProto(new[] { protoContent });

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.DynamicAssemblyName);
        Assert.NotNull(result.Types);
        Assert.NotNull(result.MessageNames);

        // Verify nested types are created
        var outerType = result.Types.FirstOrDefault(t => t.Name == "OuterMessage");
        Assert.NotNull(outerType);

        // Check that nested types exist
        var innerMessageType = result.Types.FirstOrDefault(t => t.Name == "InnerMessage");
        var nestedMessageType = result.Types.FirstOrDefault(t => t.Name == "NestedMessage");
        var deeplyNestedType = result.Types.FirstOrDefault(t => t.Name == "DeeplyNested");

        Assert.NotNull(innerMessageType);
        Assert.NotNull(nestedMessageType);
        Assert.NotNull(deeplyNestedType);
    }

    [Fact]
    public void CompileProto_Should_Handle_Complex_Imbricated_Structure()
    {
        // Arrange
        var protoContent = @"
            syntax = ""proto3"";
            package test;
            
            message Company {
                string name = 1;
                int32 founded_year = 2;
                
                message Department {
                    string name = 1;
                    int32 employee_count = 2;
                    
                    message Employee {
                        string name = 1;
                        int32 id = 2;
                        string position = 3;
                        
                        message Address {
                            string street = 1;
                            string city = 2;
                            string country = 3;
                        }
                        
                        Address address = 4;
                    }
                    
                    repeated Employee employees = 3;
                }
                
                repeated Department departments = 3;
            }
        ";

        // Act
        var result = _sut.CompileProto(new[] { protoContent });

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.DynamicAssemblyName);
        Assert.NotNull(result.Types);
        Assert.NotNull(result.MessageNames);

        // Verify complex hierarchy
        var companyType = result.Types.FirstOrDefault(t => t.Name == "Company");
        var departmentType = result.Types.FirstOrDefault(t => t.Name == "Department");
        var employeeType = result.Types.FirstOrDefault(t => t.Name == "Employee");
        var addressType = result.Types.FirstOrDefault(t => t.Name == "Address");

        Assert.NotNull(companyType);
        Assert.NotNull(departmentType);
        Assert.NotNull(employeeType);
        Assert.NotNull(addressType);

        // Verify inheritance/containment relationships
        var companyProperties = companyType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var departmentProperties = departmentType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var employeeProperties = employeeType.GetProperties(BindingFlags.Public | BindingFlags.Instance);

        Assert.True(companyProperties.Length >= 2); // name, founded_year
        Assert.True(departmentProperties.Length >= 2); // name, employee_count
        Assert.True(employeeProperties.Length >= 4); // name, id, position, address
    }

    [Fact]
    public void CompileProto_Should_Handle_Multiple_Proto_Files()
    {
        // Arrange
        var protoFile1 = @"
            syntax = ""proto3"";
            package test;
            
            message Person {
                string name = 1;
                int32 age = 2;
            }
        ";

        var protoFile2 = @"
            syntax = ""proto3"";
            package test;
            
            message Address {
                string street = 1;
                string city = 2;
            }
        ";

        var protoFile3 = @"
            syntax = ""proto3"";
            package test;
            
            message Contact {
                Person person = 1;
                Address address = 2;
            }
        ";

        // Act
        var result = _sut.CompileProto(new[] { protoFile1, protoFile2, protoFile3 });

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.DynamicAssemblyName);
        Assert.NotNull(result.Types);
        Assert.NotNull(result.MessageNames);

        // Verify all types from different files exist
        var personType = result.Types.FirstOrDefault(t => t.Name == "Person");
        var addressType = result.Types.FirstOrDefault(t => t.Name == "Address");
        var contactType = result.Types.FirstOrDefault(t => t.Name == "Contact");

        Assert.NotNull(personType);
        Assert.NotNull(addressType);
        Assert.NotNull(contactType);
    }

    [Fact]
    public void CompileProto_Should_Throw_Exception_When_Invalid_Proto_Content()
    {
        // Arrange
        var invalidProtoContent = @"
            syntax = ""proto3"";
            package test;
            
            message InvalidMessage {
                // Missing field type and name
                1;
            }
        ";

        // Act & Assert
        Assert.Throws<Exception>(() => _sut.CompileProto(new[] { invalidProtoContent }));
    }

    [Fact]
    public void CompileProto_Should_Return_Assembly_With_Correct_Assembly_Name()
    {
        // Arrange
        var protoContent = @"
            syntax = ""proto3"";
            package test;
            
            message TestMessage {
                string field1 = 1;
                int32 field2 = 2;
            }
        ";

        // Act
        var result = _sut.CompileProto(new[] { protoContent });

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.DynamicAssemblyName);
        Assert.Contains("TestMessage", result.DynamicAssemblyName);
        Assert.Contains("Proto2Json", result.DynamicAssemblyName);
    }
}