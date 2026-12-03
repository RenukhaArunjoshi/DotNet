using System;
using System.Diagnostics;
using System.Web.Http;
using LoanApi.Data;
using LoanApi.Models;

namespace LoanApi.Controllers
{
    [RoutePrefix("api/loans")]
    public class LoansController : ApiController
    {
        private readonly LoanRepository repository = new LoanRepository();

        [HttpGet, Route("")]
        public IHttpActionResult GetAll() => Execute(() => Ok(repository.GetAll()));

        [HttpGet, Route("{id:int}", Name = "GetLoan")]
        public IHttpActionResult Get(int id) => Execute(() =>
        {
            if (id <= 0) return BadRequest("Id must be positive.");
            var loan = repository.Get(id);
            if (loan == null) return NotFound();
            return Ok(loan);
        });

        [HttpPost, Route("")]
        public IHttpActionResult Post(LoanRequest loan) => Execute(() =>
        {
            var error = ValidateLoan(loan);
            if (error != null) return error;
            var created = repository.Create(loan);
            return CreatedAtRoute("GetLoan", new { id = created.Id }, created);
        });

        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Put(int id, LoanRequest loan) => Execute(() =>
        {
            if (id <= 0) return BadRequest("Id must be positive.");
            var error = ValidateLoan(loan);
            if (error != null) return error;
            if (!repository.Update(id, loan)) return NotFound();
            return Ok(new { message = "Loan updated.", id });
        });

        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id) => Execute(() =>
        {
            if (id <= 0) return BadRequest("Id must be positive.");
            if (!repository.Delete(id)) return NotFound();
            return Ok(new { message = "Loan deleted.", id });
        });

        private IHttpActionResult ValidateLoan(LoanRequest loan)
        {
            if (loan == null) return BadRequest("A JSON request body is required.");
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (string.IsNullOrWhiteSpace(loan.CustomerName)) return BadRequest("CustomerName is required.");
            if (decimal.Round(loan.Amount, 2) != loan.Amount) return BadRequest("Amount must have at most two decimal places.");
            return null;
        }

        private IHttpActionResult Execute(Func<IHttpActionResult> action)
        {
            try { return action(); }
            catch (Exception ex)
            {
                Trace.TraceError("Loan API failure: {0}", ex);
                return InternalServerError();
            }
        }
    }
}
