using Microsoft.AspNetCore.Mvc;
using PrimeiraAPI.Models;
using PrimeiraAPI.Repositories;
using PrimeiraAPI.ViewModel;
using System;

namespace PrimeiraAPI.Controllers
{
    [ApiController]
    [Route("api/v1/employee")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeController(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository
                ?? throw new ArgumentNullException(nameof(employeeRepository));
        }

        [HttpPost]
        public IActionResult Add(EmployeeViewModel employeeView)
        {
            var employee = new Employee(employeeView.Name, employeeView.Age, null);

            _employeeRepository.Add(employee);

            return Ok("Funcionário adicionado com sucesso!");
        }

        [HttpGet]
        public IActionResult Get()
        {
            var employees = _employeeRepository.Get();

            return Ok(employees);
        }

        [HttpGet("{id}")]
        public IActionResult FindById(int id)
        {
            var employee = _employeeRepository.GetById(id);

            return Ok(employee);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, EmployeeViewModel employeeView)
        {
            var employee = _employeeRepository.GetById(id);

            if (employee == null)
                return NotFound("Funcionário não encontrado.");

            employee.Name = employeeView.Name;
            employee.Age = employeeView.Age;

            _employeeRepository.Update(employee);

            return Ok("Funcionário atualizado com sucesso!");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var employee = _employeeRepository.GetById(id);

            if (employee == null)
                return NotFound("Funcionário não encontrado.");

            _employeeRepository.Delete(employee);

            return Ok("Funcionário removido com sucesso!");
        }



    }
}