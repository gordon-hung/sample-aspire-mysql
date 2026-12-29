using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using SampleAspireMySQL.Core.ApplicationServices;

namespace SampleAspireMySQL.Core.ApplicationServices;
public record UserGetByUsernameRequest(
	string Username) : IRequest<UserInfoResponse?>;
