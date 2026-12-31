cmake_minimum_required(VERSION 3.16)
project(polyfit LANGUAGES CXX)

set(CMAKE_CXX_STANDARD 17)
set(CMAKE_CXX_STANDARD_REQUIRED ON)
set(CMAKE_CXX_EXTENSIONS OFF)

# Header-only, so there is nothing to compile.
add_library(polyfit INTERFACE)
target_include_directories(polyfit INTERFACE src)

add_executable(demo examples/demo.cpp)
target_link_libraries(demo PRIVATE polyfit)

enable_testing()
add_executable(polyfit_test tests/polyfit_test.cpp)
target_link_libraries(polyfit_test PRIVATE polyfit)
add_test(NAME polyfit_test COMMAND polyfit_test)
