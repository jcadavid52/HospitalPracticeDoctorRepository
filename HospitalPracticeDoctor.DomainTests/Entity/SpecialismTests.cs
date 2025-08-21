using HospitalPracticeDoctor.Domain.Exceptions;

namespace HospitalPracticeDoctor.DomainTests.Entity
{
    public class SpecialismTests
    {
        private readonly SpecialismDataBuilder _specialismDataBuilder;

        public SpecialismTests()
        {
            _specialismDataBuilder = new SpecialismDataBuilder();
        }

        [Fact]
        public void CreateSpecialism_ValidData_ReturnsValidObject()
        {
            //Arrange
            var name = "Pediatrics";

            //Act
            var specialism = _specialismDataBuilder
                                .WithName(name)
                                .Build();

            //Assert
            Assert.NotNull(specialism);
            Assert.Equal(name,specialism.Name.Value);
        }

        [Theory]
        [InlineData("Name")]
        public void CreateSpecialism_ShouldThrowPropertieLengthException_WhenMinAndMaxLengthProperty(string invalidPropertie)
        {
            var specialismMaxLengthBuild = new SpecialismDataBuilder();
            var specialismMinLengthBuild = new SpecialismDataBuilder();

            //Arrange && Act
            switch (invalidPropertie)
            {
                case "Name":
                    specialismMinLengthBuild.WithName("C");
                    specialismMaxLengthBuild.WithName("Lorem ipsum dolor sit amet, consectetur adipiscing elit.");
                    break;
            }

            // Assert
            Assert.Throws<PropertieLengthException>(() =>
            {
                specialismMinLengthBuild.Build();
            });

            Assert.Throws<PropertieLengthException>(() =>
            {
                specialismMaxLengthBuild.Build();
            });
        }

        [Theory]
        [InlineData("Name")]
        public void CreateSpecialism_ShouldThrowPropertieRequiredException_WhenPropertiesAreEmpty(string invalidPropertie)
        {
            // Arrange && Act
            switch (invalidPropertie)
            {
                case "Name":
                    _specialismDataBuilder.WithName(string.Empty);
                    break;
            }

            //Assert
            Assert.Throws<PropertieRequiredException>(() =>
            {
                _specialismDataBuilder.Build();
            });
        }
    }
}
