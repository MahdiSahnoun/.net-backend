using E_sante.Authentification;
using E_sante.Models;
using E_sante.Repositories.Pharmacien_Rep;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IConfiguration configuration;
    private readonly IPharmacienRepository repository;


    public AuthController(UserManager<ApplicationUser> userManager, IConfiguration configuration, IPharmacienRepository repository)
    {
        this.userManager = userManager;
        this.configuration = configuration;
        this.repository = repository;
    }


    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] NewPharmacienDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            Nom = dto.Nom,
            Prenom = dto.Prenom,
            Role = "Admin"
        };
        // 3️⃣ Create Pharmacien record
        var newPharmacien = new Pharmacien
        {
            Nom = dto.Nom,
            Prenom = dto.Prenom,
            Email = dto.Email,
            MotDePasse = dto.MotDePasse // optional: you might not want to store plain password
        };


        var result = await userManager.CreateAsync(user, dto.MotDePasse);
        if (result.Succeeded)
        {
            // Ajouter rôle Pharmacien par défaut
            await userManager.AddToRoleAsync(user, "Admin");
            var created = await repository.CreatePharmacien(newPharmacien);
            return CreatedAtAction(nameof(GetPharmacienById), new { id = created.PharmacienId }, created);
        }

        return BadRequest(result.Errors);

    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var user = await userManager.FindByEmailAsync(dto.Email);
        if (user != null && await userManager.CheckPasswordAsync(user, dto.MotDePasse))
        {
            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Email),
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Email, user.Email),   // <-- Le vrai email claim
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
            var roles = await userManager.GetRolesAsync(user);  
            if (roles.Any())
                claims.Add(new Claim(ClaimTypes.Role, roles.First()));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:SecretKey"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds);

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                expiration = token.ValidTo,
                username = dto.Email,
                role = roles.FirstOrDefault()   // 🟦 Swagger will show this
            });
        }

        return Unauthorized("Identifiants invalides");
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetPharmacienById(int id)
    {
        var ph = await repository.GetPharmacienById(id);
        if (ph == null) return NotFound("Pharmacien inexistant");
        return Ok(ph);
    }
    [HttpGet("users-with-roles")]
//[Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetUsersWithRoles()
    {
        var users = new List<object>();

        // Récupère TOUS les users
        var allUsers = await userManager.Users.ToListAsync();

        foreach (var user in allUsers)
        {
            // Récupère les rôles de chaque user
            var roles = await userManager.GetRolesAsync(user);

            users.Add(new
            {
                Id = user.Id,
                Email = user.Email,
                Nom = user.Nom,
                Prenom = user.Prenom,
                Roles = roles.ToArray()  // ["Pharmacien", "Admin"]
            });
        }

        return Ok(users);
    }
    [HttpDelete("users/{id}")]
    //[Authorize(Roles = "Admin")]  // à activer en prod
    public async Task<IActionResult> DeleteUser(string id)
    {
        // 1. Chercher le user
        var user = await userManager.FindByIdAsync(id);
        if (user == null)
            return NotFound("pas d'utilsateur avec cette id");

        // 2. (Optionnel) supprimer ses rôles d’abord
        var roles = await userManager.GetRolesAsync(user);
        if (roles.Any())
        {
            var removeRolesResult = await userManager.RemoveFromRolesAsync(user, roles);
            if (!removeRolesResult.Succeeded)
                return BadRequest(removeRolesResult.Errors);
        }

        // 3. Supprimer le user Identity
        var result = await userManager.DeleteAsync(user);
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return NoContent(); // 204
    }



}
