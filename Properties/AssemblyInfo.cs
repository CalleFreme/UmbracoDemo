/*
* The purpose of this file is to allow the internal members of the project
* to be visible to the test project, so that we can write tests for 
* internal methods and classes without having to make them public.
*/
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("UmbracoDemo.Tests")]