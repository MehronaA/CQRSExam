using System;
using System.Runtime.Serialization;
using Application.Auth.Commands;
using Application.Auth.DTOs;
using Application.Auth.Handlers;
using Application.Auth.Queries;
using Application.Auth.Validators;
using Application.Common.Results;
using Application.Courses.Commands;
using Application.Courses.DTOs;
using Application.Courses.Handlers;
using Application.Courses.Queries;
using Application.Courses.Validators;
using Application.Groups.Commands;
using Application.Groups.DTOs;
using Application.Groups.Handlers;
using Application.Groups.Queries;
using Application.Groups.Validators;
using Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
   public static void AddApplicationServices(this IServiceCollection services)
    {
        // Register application services here
        //user
        services.AddScoped<IQueryHandler<UserGetQuery, PagedResult<List<GetUserDTO>>>, GetQueryHandler>();
        services.AddScoped<ICommandHandler<LoginCommand, Result<string>>, LoginCommandHandler>();
        services.AddScoped<ICommandHandler<RegisterCommand, Result<string>>, RegisterCommandHandler>();
        //group
        services.AddScoped<ICommandHandler<GroupCreateCommand, Result<string>>, CreateGroupCommandHandler>();
        services.AddScoped<ICommandHandler<GroupDeleteCommand, Result<string>>, DeleteGroupCommandHandler>();
        services.AddScoped<ICommandHandler<GroupUpdateCommand, Result<string>>, UpdateGroupCommandHandler>();
        services.AddScoped<IQueryHandler<GroupGetByIdQuery, Result<GetGroupDTO>>, GetByIdGroupQueryHandler>();
        services.AddScoped<IQueryHandler<GroupGetQuery, PagedResult<List<GetGroupDTO>>>, GetGroupQueryHandler>();
        //course
        services.AddScoped<ICommandHandler<CourseCreateCommand, Result<string>>, CreateCourseCommandHandler>();
        services.AddScoped<ICommandHandler<CourseDeleteCommand, Result<string>>, DeleteCourseCommandHandler>();
        services.AddScoped<ICommandHandler<CourseUpdateCommand, Result<string>>, UpdateCourseCommandHandler>();
        services.AddScoped<IQueryHandler<CourseGetByIdQuery, Result<CourseGetDTO>>, GetByIdCourseQueryHandler>();
        services.AddScoped<IQueryHandler<CourseGetQuery, PagedResult<List<CourseGetDTO>>>, GetCourseQueryHandler>();
        
        //validators
        //user
        services.AddScoped<IValidator<LoginCommand>, LoginValidator>();
        services.AddScoped<IValidator<RegisterCommand>, RegisterValidator>();

        //group
        services.AddScoped<IValidator<GroupCreateCommand>, GroupCreateValidator>();
        services.AddScoped<IValidator<GroupUpdateCommand>, GroupUpdateValidator>();

        //course
        services.AddScoped<IValidator<CourseCreateCommand>, CourseCreateValidator>();
        services.AddScoped<IValidator<CourseUpdateCommand>, CourseUpdateValidator>();


        
    }

}
