using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Infrastructure.Integrations.Qore.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbokiFx_bdc.Infrastructure.Mappings
{
    public static class ApiMapper
    {
        public static VerifyBVNDto MapToValidateBVNDto(VerifyBvnRsp response)
        {

            var bvn = new Bvndto
            {
                firstname = response.bvn.firstname,
                lastname = response.bvn.lastname,
                state_of_residence = response.bvn.state_of_residence,
                marital_status = response.bvn.marital_status,
                email = response.bvn.email,
                birthdate = response.bvn.birthdate,
                gender = response.bvn.gender,
                middlename = response.bvn.middlename,
                watch_listed = response.bvn.watch_listed,
                phone = response.bvn.phone,
                residential_address = response.bvn.residential_address,
                enrollment_bank = response.bvn.enrollment_bank,
                lga_of_residence = response.bvn.lga_of_residence,
                nationality = response.bvn.nationality,
                photo = response.bvn.photo,
                bvn = response.bvn.bvn

            };

            return new VerifyBVNDto
            {
                bvn = bvn,
                status = response.status.status,
                Dob = response.applicant.Dob,
                Firstname = response.applicant.Firstname,
                Lastname = response.applicant.Lastname

            };
        }
        public static VerifyNINDto MapToValidateNINDto(VerifyNINRsp response)
        {
            var nin = new VNinDto
            {
                Gender = response.Nin.Gender,
                Birthdate = response.Nin.Birthdate,
                Firstname = response.Nin.Firstname,
                Lastname = response.Nin.Lastname,
                Middlename = response.Nin.Middlename,
                Phone = response.Nin.Phone,
                Photo = response.Nin.Photo,
                vNin = response.Nin.vNin,

            };
            return new VerifyNINDto
            {
                Id = response.Id,
                VNin = nin
            };
        }
    }
}
