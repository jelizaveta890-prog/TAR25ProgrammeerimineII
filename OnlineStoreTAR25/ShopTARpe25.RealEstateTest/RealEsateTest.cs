

using ShopTARpe25.Core.Dto;
using ShopTARpe25.Core.ServiceInterface;
using ShopTARpe25.Data;

namespace ShopTARpe25.RealEstateTest
{
    public class RealEstateTest : TestBase
    {
        [Fact]
        public async Task ShouldNot_AddEmptyRealEstate_WhenReturnResult()
        {
            // Arrange
            RealEstateDto dto = new()
            {
                Area = 120.5,
                Address = "Test location",
                RoomNumber = 3,
                BuildingType = "house",
                CreatedAt = DateTime.UtcNow,
                ModifiedAt = DateTime.UtcNow,
            };

            //Act Siin tuleb kutsuda RealEstate Create meetod esile
            var result = await Svc<IRealEstateServices>().Create(dto);

            //Assert
            Assert.NotNull(result);
        }

        //teha test, kus otsib ankeeti id alusel, aga seda ei ole andmebaasis
        //tuli vaade, mis ei sobi rakenduse jaoks.
        [Fact]
        public async Task ShouldNot_GetByIdRealEstate_WhenReturnsEqual()
        {
            //Arrange
            Guid databaseGuid = Guid.Parse("d3661e93-4701-40a7-9770-ef18cd3a3253");
            Guid wrongGuid = Guid.NewGuid();

            //Act
            await Svc<IRealEstateServices>().DetailAsync(databaseGuid);

            //Assert
            //vastupidist loogikat tuleb kasutada
            Assert.NotEqual(wrongGuid, databaseGuid);
        }

        [Fact]
        public async Task Should_GetByIdRealestate_WhenReturnsEqual()
        {
            //arrange
            //see guid on juba andmebaasis olemas ankeedi juures
            Guid databaseGuid = Guid.Parse("d3661e93-4701-40a7-9770-ef18cd3a3253");
            //kui vajutad nupule, siis see guid saadetakse andmebaasi, mida võrreldakse
            Guid guid = Guid.Parse("d3661e93-4701-40a7-9770-ef18cd3a3253");

            //act
            await Svc<IRealEstateServices>().DetailAsync(guid);

            //assert
            Assert.Equal(databaseGuid, guid);
        }

        //kustutamise meetotit on vaja testida. Andmebaasis on ankeet, mida 
        //tahan ära kustutada
        [Fact]
        public async Task Should_DeleteByIdRealEstate_WhenDeleteRealEstate()
        {
            //arrange
            //vaja oleks mockida ankeeti e teha meetod, kus on nakeedi andmed
            RealEstateDto dto = MockRealEstateData();

            //act
            var addRealEstate = await Svc<IRealEstateServices>().Create(dto);
            var deleteRealEstate = await Svc<IRealEstateServices>().Delete((Guid)addRealEstate.Id);

            //assert
            //võrdlen Id-sid, kas kustutasin selle ära, mis oli andmebaasis
            Assert.Equal(addRealEstate.Id, deleteRealEstate.Id);
        }

        //mul on kaks ankeeti loodud ja ühe kustutan ära
        //assertis võrdlen, kas need kaks on ühesugused
        [Fact]
        public async Task ShouldNot_DeleteByIdRealEstate_WhenDidNotDeleteRealestate()
        {
            //arrange
            var dto = MockRealEstateData();

            //act 
            var realEstate1 = await Svc<IRealEstateServices>().Create(dto);
            var realEstate2 = await Svc<IRealEstateServices>().Create(dto);

            var result = await Svc<IRealEstateServices>().Delete((Guid)realEstate2.Id);

            //assert
            Assert.NotEqual(realEstate1.Id, result.Id);
        }

        //uuendab andmeid
        [Fact]
        public async Task Should_UpdateRealEstate_WhenUpdateData()
        {
            //arrange
            var guid = new Guid("d3661e93-4701-40a7-9770-ef18cd3a3253");

            RealEstateDto dto = MockRealEstateData();

            RealEstateDto domain = new();

            domain.Id = guid;
            domain.Area = 200.0;
            domain.Address = "Update Location";
            domain.RoomNumber = 5;
            domain.BuildingType = "Villa";
            domain.CreatedAt = DateTime.UtcNow;
            domain.ModifiedAt = DateTime.UtcNow;

            //act
            await Svc<IRealEstateServices>().Update(dto);

            //assert, 5tk teha
            Assert.Equal(domain.Id, guid);
            Assert.NotEqual(dto.Area, domain.Area);
            Assert.NotEqual(dto.RoomNumber, domain.RoomNumber);
            //Võrrelda RoomNumbrit ja kasutada DoesNotMatch
            //DoesNotMatch tahab string andmetüüpe
            Assert.DoesNotMatch(dto.RoomNumber.ToString(), domain.RoomNumber.ToString());
            Assert.DoesNotMatch(dto.Address, domain.Address);
        }

        [Fact]
        public async Task Should_UpdateRealEstate_WhenUpdateDataVersion2()
        {
            //tuleb kasutada MockRealEstateDataUpdate ja MockRealEstateData2
            RealEstateDto dto = MockRealEstateData2();
            RealEstateDto updateDto = MockRealEstateDataUpdate();

            var createRealEstate = await Svc<IRealEstateServices>().Create(dto);
            var result = await Svc<IRealEstateServices>().Update(updateDto);

            //assert
            Assert.DoesNotMatch(createRealEstate.Address, result.Address);
            Assert.NotEqual(createRealEstate.ModifiedAt, result.ModifiedAt);
        }

        //kasutame ankeeti, kus kõik andmed on NULL
        //tuleb kasutada Create ja Update ära
        [Fact]
        public async Task ShouldNot_UpdateRealEstate_WhenDidNotUpdateData()
        {
            //arrange
            //kasutate MockRealEstateData meetodit, kus on andmed
            //tuleb kasutada Create meetodit, et andmed luua
            RealEstateDto dto = MockRealEstateData();
            RealEstateDto nullDto = MockNullRealEstateData();

            //tuleb teha uus meetod nimega MockNullRealEstateData(),
            //kus on tühjad andmed e null või ""
            var createRealEstate = await Svc<IRealEstateServices>().Create(dto);
            var result = await Svc<IRealEstateServices>().Update(nullDto);

            //assert
            //toimub võrdlemine, et andmed ei ole võrdsed
            Assert.NotEqual(createRealEstate.Id, result.Id);
            Assert.NotEqual(createRealEstate.Address, result.Address);
        }
       
        [Fact]
        public async Task ShouldCreateData_CreateRealEstateWithNegativeArea_WhenAreaIsnegative()
        {
            //arrage
            RealEstateDto dto = MockRealEstateNegativeAreaData();

            //act
            var result = await Svc<IRealEstateServices>().Create(dto);

            //assert
            //kontrollime, et kas loodud kinnisvara objekt
            //aksepteerib negatiivset pindala
            Assert.NotNull(result);
        }

        //test kontrollib, et kas realestate kustutamisel kauob
        //ankeet süsteemist
        //tuleb kasutada Assertis Equal ja null

        [Fact]
        public async Task Should_RemoveRealEstateFromDatabase_WhenDelete()
        {
            // Arrange
            RealEstateDto dto = MockRealEstateData();

            // Act
            var createdRealEstate = await Svc<IRealEstateServices>().Create(dto);
            var deleteRealEstate = await Svc<IRealEstateServices>().Delete((Guid)createdRealEstate.Id);

            var result = await Svc<IRealEstateServices>().DetailAsync((Guid)createdRealEstate.Id);

            // Assert
            Assert.Equal(createdRealEstate.Id, deleteRealEstate.Id);
            Assert.Null(result);
        }

        //test kontrollib, et Realestate  RoomNumber-i uuendamisel muutuks see DB-s ära

        [Fact]
        public async Task Should_UpdateRealEstateRoomNumber_WhenUpdateNr()
        {
            //arrange
            RealEstateDto dto = MockRealEstateData();
            var createdRealEstate = await Svc<IRealEstateServices>().Create(dto);

            //loo täiesti uus DTO uuendamiseks, kus tracking viga ei leitud
            RealEstateDto updateDto = MockRealEstateDataUpdate();
            //uuendame ainult RoomaNumber muutujat

            //act
            updateDto.RoomNumber = 10;
            //kasutame Create-i, et vältida viga
            var result = await Svc<IRealEstateServices>().Update(updateDto);

            //assert
            //kuidas teha Assertis niimodi, et kas uuendas tubade arvu nr 10 peale
            Assert.Equal(10, result.RoomNumber);
            Assert.NotEqual(createdRealEstate.RoomNumber, result.RoomNumber);

        }

        //kontrollime, kas ModifiedAt muutubpeale uuendamist
        [Fact]
        public async Task Should_UpdateModifiedAt_WhenUpdateData()
        {
            //arrange
            var create = await Svc<IRealEstateServices>().Create(MockRealEstateData());

            //act
            var update = await Svc<IRealEstateServices>().Update(MockRealEstateData2());

            //assert
            Assert.NotEqual(create.ModifiedAt, update.ModifiedAt);
        }
        //Kasuta Assert.NotNull ja Assert.Null, et kontrollida, kas objekt leiti.
        //Kasuta Assert.Equal, et kontrollida oodatud väärtusi.
        //Kasuta Assert.NotEqual, et kontrollida, et väärtus muutus.
        //Kasuta Assert.ThrowsAsync<TException>, kui teenus peab vigase sisendi korral erindi viskama.
        //Kasuta Assert.InRange, kui väärtus peab jääma lubatud vahemikku.
        // Kasuta Assert.NotNull ja Assert.Null, et kontrollida, kas objekt leiti.
        [Fact]
        public async Task Should_CheckIfExists_WhenGetById()
        {
            // Arrange
            RealEstateDto dto = MockRealEstateData();
            var created = await Svc<IRealEstateServices>().Create(dto);

            // Act
            var found = await Svc<IRealEstateServices>().DetailAsync((Guid)created.Id);
            var notFound = await Svc<IRealEstateServices>().DetailAsync(Guid.NewGuid());

            // Assert
            Assert.NotNull(found);
            Assert.Null(notFound);
        }

        // Kasuta Assert.Equal, et kontrollida oodatud väärtusi.
        [Fact]
        public async Task Should_CheckExpectedValues_WhenCreateRealEstate()
        {
            // Arrange
            RealEstateDto dto = MockRealEstateData2();

            // Act
            var created = await Svc<IRealEstateServices>().Create(dto);

            // Assert
            Assert.Equal(dto.Address, created.Address);
            Assert.Equal(dto.RoomNumber, created.RoomNumber);
            Assert.Equal(dto.BuildingType, created.BuildingType);
        }

        [Fact]
        public async Task Should_CheckIfValueChanged_WhenUpdateRealEstate()
        {
            // Arrange
            RealEstateDto dto = MockRealEstateData();
            var created = await Svc<IRealEstateServices>().Create(dto);

            // Puhasta EF Core mälu, et sama Id-ga objekt ei tekitaks konflikti
            Svc<ShopTARpe25Context>().ChangeTracker.Clear();

            RealEstateDto updatedDto = MockRealEstateDataUpdate();
            updatedDto.Id = created.Id;

            // Act
            var updated = await Svc<IRealEstateServices>().Update(updatedDto);

            // Assert
            Assert.NotEqual(created.Address, updated.Address);
            Assert.NotEqual(created.Area, updated.Area);
        }


        // Kasuta Assert.ThrowsAsync<TException>, kui teenus peab vigase sisendi korral erindi viskama.
        [Fact]
        public async Task Should_ThrowException_WhenDeleteInvalidId()
        {
            // Arrange
            Guid nonExistentId = Guid.NewGuid();

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(async () =>
            {
                await Svc<IRealEstateServices>().Delete(nonExistentId);
            });
        }
        // Kasuta Assert.InRange, kui väärtus peab jääma lubatud vahemikku.
        [Fact]
        public async Task Should_CheckAreaRange_WhenCreateRealEstate()
        {
            // Arrange
            RealEstateDto dto = MockRealEstateData2(); // Area = 120.00

            // Act
            var created = await Svc<IRealEstateServices>().Create(dto);

            // Assert
            Assert.InRange((double)created.Area, 50.0, 200.0);
        }


        private RealEstateDto MockRealEstateNegativeAreaData()
        {
            return new RealEstateDto
            {
                Area = -55,
                Address = "TestAddress",
                RoomNumber = 1,
                BuildingType = "TestBuildingType",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now
            };
        }

        private RealEstateDto MockRealEstateData()
        {
            return new RealEstateDto
            {
                Area = 88.65,
                Address = "TestAddress",
                RoomNumber = 1,
                BuildingType = "TestBuildingType",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now
            };
        }

        private RealEstateDto MockRealEstateData2()
        {
            return new RealEstateDto
            {
                Area = 120.00,
                Address = "Sample Address",
                RoomNumber = 8,
                BuildingType = "House",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now
            };
        }

        private RealEstateDto MockRealEstateDataUpdate()
        {
            return new RealEstateDto
            {
                Area = 100.00,
                Address = "Woodland",
                RoomNumber = 2,
                BuildingType = "Hideout",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now
            };
        }

        private RealEstateDto MockNullRealEstateData()
        {
            return new RealEstateDto
            {
                Area = null,
                Address = "jhuigh",
                RoomNumber = 0,
                BuildingType = "asd",
                CreatedAt = null,
                ModifiedAt = null
            };
        }

    }
}