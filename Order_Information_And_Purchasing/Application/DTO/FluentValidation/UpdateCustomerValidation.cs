using FluentValidation;
using Order_Information_And_Purchasing.Application.DTO.CustomerDTO;

namespace Order_Information_And_Purchasing.Application.DTO.FluentValidation
{
    public class UpdateCustomerValidation : AbstractValidator<UpdateCustomerDTO>
    {
        public UpdateCustomerValidation()
        {
            // --- KİŞİSEL BİLGİLER ---

            // FirstName: Sadece doluysa uzunluk kontrolü yap
            RuleFor(x => x.FirstName)
                .MaximumLength(50).WithMessage("İsim alanı en fazla 50 karakter olabilir.")
                .When(x => !string.IsNullOrEmpty(x.FirstName));

            // LastName: Sadece doluysa uzunluk kontrolü yap
            RuleFor(x => x.LastName)
                .MaximumLength(50).WithMessage("Soyisim alanı en fazla 50 karakter olabilir.")
                .When(x => !string.IsNullOrEmpty(x.LastName));

            // BirthDate: Sadece doluysa yaş sınır kontrolü yap (Örn: 18 yaşından büyük mü?)
            RuleFor(x => x.BirthDate)
                .Must(birthDate => birthDate <= DateTime.UtcNow.AddYears(-18))
                .WithMessage("Güncelleme yapabilmek için en az 18 yaşında olmalısınız.")
                .When(x => x.BirthDate.HasValue);


            // --- İLETİŞİM BİLGİLERI ---

            // EmailAddress: Sadece doluysa e-posta format kontrolü yap
            RuleFor(x => x.EmailAddress)
                .EmailAddress().WithMessage("Lütfen geçerli bir e-posta adresi giriniz.")
                .MaximumLength(100).WithMessage("E-posta adresi en fazla 100 karakter olabilir.")
                .When(x => !string.IsNullOrEmpty(x.EmailAddress));

            // PhoneNumber: Sadece doluysa Türkiye formatı kontrolü yap
            RuleFor(x => x.PhoneNumber)
                .Matches(@"^(05|5)[0-9]{9}$").WithMessage("Lütfen geçerli bir Türkiye cep telefonu giriniz (Örn: 5551234567).")
                .When(x => !string.IsNullOrEmpty(x.PhoneNumber));


            // --- ADRES BİLGİLERİ ---

            // City: Sadece doluysa uzunluk kontrolü
            RuleFor(x => x.City)
                .MaximumLength(50).WithMessage("Şehir adı en fazla 50 karakter olabilir.")
                .When(x => !string.IsNullOrEmpty(x.City));

            // Country: Sadece doluysa uzunluk kontrolü
            RuleFor(x => x.Country)
                .MaximumLength(50).WithMessage("Ülke adı en fazla 50 karakter olabilir.")
                .When(x => !string.IsNullOrEmpty(x.Country));

            // Address: Sadece doluysa uzunluk kontrolü
            RuleFor(x => x.Address)
                .MaximumLength(250).WithMessage("Adres alanı en fazla 250 karakter olabilir.")
                .When(x => !string.IsNullOrEmpty(x.Address));


            // --- ENUM (DURUM) KONTROLLERİ ---

            // Enum alanlar null olamadığı için her zaman bir değer taşır (varsayılan 0'dır).
            // Bu yüzden IsInEnum() kullanarak gelen değerin tanımlı bir enum olup olmadığını doğrularız.
            RuleFor(x => x.Gender)
                .IsInEnum().WithMessage("Lütfen geçerli bir cinsiyet seçiniz.")
                .When(x=>x.Gender.HasValue);

            RuleFor(x => x.MemberShip)
                .IsInEnum().WithMessage("Lütfen geçerli bir üyelik tipi seçiniz.")
                .When(x=>x.MemberShip.HasValue);


            // --- EMNİYET SÜBABI (KORUMA) ---
            // Kullanıcı tüm alanları null veya boş gönderip veritabanına boşuna istek atmasın.
            RuleFor(x => x)
                .Must(x => !string.IsNullOrEmpty(x.FirstName) ||
                           !string.IsNullOrEmpty(x.LastName) ||
                           x.BirthDate.HasValue ||
                           x.Gender.HasValue||
                           x.MemberShip.HasValue||
                           !string.IsNullOrEmpty(x.EmailAddress) ||
                           !string.IsNullOrEmpty(x.PhoneNumber) ||
                           !string.IsNullOrEmpty(x.City) ||
                           !string.IsNullOrEmpty(x.Country) ||
                           !string.IsNullOrEmpty(x.Address))
                .WithMessage("Güncelleme yapabilmek için en az bir alanı doldurmalısınız.")
                .WithName("Form");
        }
    }
}
