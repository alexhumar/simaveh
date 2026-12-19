using SiMaVeh.Domain.DataSeed.Constants.DivisionesPais;
using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Localidad.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Partido.Interfaces;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Localidad.FixtureGetters.Uruguay
{
    /// <summary>
    /// Fixture getter de localidades de Uruguay. En Montevideo, sus barrios
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="partidoFixtureGetter"></param>
    public class LocalidadUruguayFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IPartidoFixtureGetter partidoFixtureGetter) : LocalidadFixtureGetter(datosEntidadBuilder, partidoFixtureGetter)
    {
        /// <summary>
        /// Initialize
        /// </summary>
        protected override void Initialize()
        {
            localidades.Add(partidoFixtureGetter.FindByNombre(ProvinciaUruguay.Artigas).Id,
            [
                datosEntidadBuilder.Build(4333, "Artigas"),
                datosEntidadBuilder.Build(4334, "Baltasar Brum"),
                datosEntidadBuilder.Build(4335, "Bella Unión"),
                datosEntidadBuilder.Build(4336, "Bernabé Rivera"),
                datosEntidadBuilder.Build(4337, "Cainsa"),
                datosEntidadBuilder.Build(4338, "Colonia Palma"),
                datosEntidadBuilder.Build(4339, "Cuareim"),
                datosEntidadBuilder.Build(4340, "Franquia"),
                datosEntidadBuilder.Build(4341, "Javier de Viana"),
                datosEntidadBuilder.Build(4342, "Masoller"),
                datosEntidadBuilder.Build(4343, "Mones Quintela"),
                datosEntidadBuilder.Build(4344, "Paso Campamento"),
                datosEntidadBuilder.Build(4345, "Pintadito"),
                datosEntidadBuilder.Build(4346, "Pueblo Sequeira"),
                datosEntidadBuilder.Build(4347, "Tomás Gomensoro"),
                datosEntidadBuilder.Build(4348, "Topador")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(ProvinciaUruguay.Canelones).Id,
            [
                datosEntidadBuilder.Build(4349, "Aguas Corrientes"),
                datosEntidadBuilder.Build(4350, "Atlántida"),
                datosEntidadBuilder.Build(4351, "Barra de Carrasco"),
                datosEntidadBuilder.Build(4352, "Barros Blancos"),
                datosEntidadBuilder.Build(4353, "Canelones"),
                datosEntidadBuilder.Build(4354, "Castellanos"),
                datosEntidadBuilder.Build(4355, "Ciudad de la Costa"),
                datosEntidadBuilder.Build(4356, "Colonia Nicolich"),
                datosEntidadBuilder.Build(4357, "Costa Azul"),
                datosEntidadBuilder.Build(4358, "Cuchilla Alta"),
                datosEntidadBuilder.Build(4359, "El Pinar"),
                datosEntidadBuilder.Build(4360, "Empalme Olmos"),
                datosEntidadBuilder.Build(4361, "Estación Tapia"),
                datosEntidadBuilder.Build(4362, "Jaureguiberry"),
                datosEntidadBuilder.Build(4363, "Joaquín Suárez"),
                datosEntidadBuilder.Build(4364, "Juanicó"),
                datosEntidadBuilder.Build(4365, "La Floresta"),
                datosEntidadBuilder.Build(4366, "La Paz"),
                datosEntidadBuilder.Build(4367, "Lagomar"),
                datosEntidadBuilder.Build(4368, "Las Piedras"),
                datosEntidadBuilder.Build(4369, "Las Toscas"),
                datosEntidadBuilder.Build(4370, "Los Cerrillos"),
                datosEntidadBuilder.Build(4371, "Marindia"),
                datosEntidadBuilder.Build(4372, "Migues"),
                datosEntidadBuilder.Build(4373, "Montes"),
                datosEntidadBuilder.Build(4374, "Neptunia"),
                datosEntidadBuilder.Build(4375, "Pando"),
                datosEntidadBuilder.Build(4376, "Parque del Plata"),
                datosEntidadBuilder.Build(4377, "Paso de Carrasco"),
                datosEntidadBuilder.Build(4378, "Piedras de Afilar"),
                datosEntidadBuilder.Build(4379, "Pinamar"),
                datosEntidadBuilder.Build(4380, "Progreso"),
                datosEntidadBuilder.Build(4381, "Salinas"),
                datosEntidadBuilder.Build(4382, "San Antonio"),
                datosEntidadBuilder.Build(4383, "San Bautista"),
                datosEntidadBuilder.Build(4384, "San Jacinto"),
                datosEntidadBuilder.Build(4385, "San Luis"),
                datosEntidadBuilder.Build(4386, "San Ramón"),
                datosEntidadBuilder.Build(4387, "Santa Lucía"),
                datosEntidadBuilder.Build(4388, "Santa Lucía del Este"),
                datosEntidadBuilder.Build(4389, "Santa Rosa"),
                datosEntidadBuilder.Build(4390, "Sauce"),
                datosEntidadBuilder.Build(4391, "Soca"),
                datosEntidadBuilder.Build(4392, "Solymar"),
                datosEntidadBuilder.Build(4393, "Tala"),
                datosEntidadBuilder.Build(4394, "Toledo"),
                datosEntidadBuilder.Build(4395, "Villa Argentina"),
                datosEntidadBuilder.Build(4396, "Villa San José")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(ProvinciaUruguay.CerroLargo).Id,
            [
                datosEntidadBuilder.Build(4397, "Aceguá"),
                datosEntidadBuilder.Build(4398, "Arbolito"),
                datosEntidadBuilder.Build(4399, "Arévalo"),
                datosEntidadBuilder.Build(4400, "Centurión"),
                datosEntidadBuilder.Build(4401, "Cerro de las Cuentas"),
                datosEntidadBuilder.Build(4402, "Fraile Muerto"),
                datosEntidadBuilder.Build(4403, "Isidoro Noblía"),
                datosEntidadBuilder.Build(4404, "Melo"),
                datosEntidadBuilder.Build(4405, "Plácido Rosas"),
                datosEntidadBuilder.Build(4406, "Ramón Trigo"),
                datosEntidadBuilder.Build(4407, "Río Branco"),
                datosEntidadBuilder.Build(4408, "Tupambaé")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(ProvinciaUruguay.Colonia).Id,
            [
                datosEntidadBuilder.Build(4409, "Barker"),
                datosEntidadBuilder.Build(4410, "Blanca Arena"),
                datosEntidadBuilder.Build(4411, "Campana"),
                datosEntidadBuilder.Build(4412, "Carmelo"),
                datosEntidadBuilder.Build(4413, "Colonia del Sacramento"),
                datosEntidadBuilder.Build(4414, "Colonia Valdense"),
                datosEntidadBuilder.Build(4415, "Conchillas"),
                datosEntidadBuilder.Build(4416, "Cufré"),
                datosEntidadBuilder.Build(4417, "El Semillero"),
                datosEntidadBuilder.Build(4418, "Florencio Sánchez"),
                datosEntidadBuilder.Build(4419, "Juan Lacaze"),
                datosEntidadBuilder.Build(4420, "La Paz"),
                datosEntidadBuilder.Build(4421, "Miguelete"),
                datosEntidadBuilder.Build(4422, "Nueva Helvecia"),
                datosEntidadBuilder.Build(4423, "Nueva Palmira"),
                datosEntidadBuilder.Build(4424, "Ombúes de Lavalle"),
                datosEntidadBuilder.Build(4425, "Riachuelo"),
                datosEntidadBuilder.Build(4426, "Rosario"),
                datosEntidadBuilder.Build(4427, "Santa Ana"),
                datosEntidadBuilder.Build(4428, "Tarariras")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(ProvinciaUruguay.Durazno).Id,
            [
                datosEntidadBuilder.Build(4429, "Aguas Buenas"),
                datosEntidadBuilder.Build(4430, "Blanquillo"),
                datosEntidadBuilder.Build(4431, "Carlos Reyles"),
                datosEntidadBuilder.Build(4432, "Durazno"),
                datosEntidadBuilder.Build(4433, "Feliciano"),
                datosEntidadBuilder.Build(4434, "La Paloma"),
                datosEntidadBuilder.Build(4435, "Pueblo Centenario"),
                datosEntidadBuilder.Build(4436, "San Jorge"),
                datosEntidadBuilder.Build(4437, "Santa Bernardina"),
                datosEntidadBuilder.Build(4438, "Sarandí del Yi"),
                datosEntidadBuilder.Build(4439, "Villa del Carmen")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(ProvinciaUruguay.Flores).Id,
            [
                datosEntidadBuilder.Build(4440, "Andresito"),
                datosEntidadBuilder.Build(4441, "Cerro Colorado"),
                datosEntidadBuilder.Build(4442, "Ismael Cortinas"),
                datosEntidadBuilder.Build(4443, "Trinidad")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(ProvinciaUruguay.Florida).Id,
            [
                datosEntidadBuilder.Build(4444, "25 de Agosto"),
                datosEntidadBuilder.Build(4445, "25 de Mayo"),
                datosEntidadBuilder.Build(4446, "Alejandro Gallinal"),
                datosEntidadBuilder.Build(4447, "Capilla del Sauce"),
                datosEntidadBuilder.Build(4448, "Cardal"),
                datosEntidadBuilder.Build(4449, "Casupá"),
                datosEntidadBuilder.Build(4450, "Chamizo"),
                datosEntidadBuilder.Build(4451, "Florida"),
                datosEntidadBuilder.Build(4452, "Fray Marcos"),
                datosEntidadBuilder.Build(4453, "Goñi"),
                datosEntidadBuilder.Build(4454, "Illescas"),
                datosEntidadBuilder.Build(4455, "Independencia"),
                datosEntidadBuilder.Build(4456, "La Cruz"),
                datosEntidadBuilder.Build(4457, "Mendoza"),
                datosEntidadBuilder.Build(4458, "Mendoza Chico"),
                datosEntidadBuilder.Build(4459, "Nico Pérez"),
                datosEntidadBuilder.Build(4460, "Reboledo"),
                datosEntidadBuilder.Build(4461, "San Gabriel"),
                datosEntidadBuilder.Build(4462, "Sarandí Grande")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(ProvinciaUruguay.Lavalleja).Id,
            [
                datosEntidadBuilder.Build(4463, "Estación Solís"),
                datosEntidadBuilder.Build(4464, "José Batlle y Ordóñez"),
                datosEntidadBuilder.Build(4465, "José Pedro Varela"),
                datosEntidadBuilder.Build(4466, "Mariscala"),
                datosEntidadBuilder.Build(4467, "Minas"),
                datosEntidadBuilder.Build(4468, "Pirarajá"),
                datosEntidadBuilder.Build(4469, "Polanco Norte"),
                datosEntidadBuilder.Build(4470, "Solís de Mataojo"),
                datosEntidadBuilder.Build(4471, "Villa del Rosario"),
                datosEntidadBuilder.Build(4472, "Villa Serrana"),
                datosEntidadBuilder.Build(4473, "Zapicán")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(ProvinciaUruguay.Maldonado).Id,
            [
                datosEntidadBuilder.Build(4474, "Aiguá"),
                datosEntidadBuilder.Build(4475, "Balneario Buenos Aires"),
                datosEntidadBuilder.Build(4476, "Garzón"),
                datosEntidadBuilder.Build(4477, "José Ignacio"),
                datosEntidadBuilder.Build(4478, "La Barra"),
                datosEntidadBuilder.Build(4479, "Las Flores"),
                datosEntidadBuilder.Build(4480, "Maldonado"),
                datosEntidadBuilder.Build(4481, "Manantiales"),
                datosEntidadBuilder.Build(4482, "Pan de Azúcar"),
                datosEntidadBuilder.Build(4483, "Piriápolis"),
                datosEntidadBuilder.Build(4484, "Playa Hermosa"),
                datosEntidadBuilder.Build(4485, "Punta Ballena"),
                datosEntidadBuilder.Build(4486, "Punta Colorada"),
                datosEntidadBuilder.Build(4487, "Punta del Este"),
                datosEntidadBuilder.Build(4488, "Punta Negra"),
                datosEntidadBuilder.Build(4489, "San Carlos"),
                datosEntidadBuilder.Build(4490, "Solís")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(ProvinciaUruguay.Montevideo).Id,
            [
                datosEntidadBuilder.Build(4491, "Abayubá"),
                datosEntidadBuilder.Build(4492, "Aguada"),
                datosEntidadBuilder.Build(4493, "Aires Puros"),
                datosEntidadBuilder.Build(4494, "Arroyo Seco"),
                datosEntidadBuilder.Build(4495, "Atahualpa"),
                datosEntidadBuilder.Build(4496, "Barrio Sur"),
                datosEntidadBuilder.Build(4497, "Bella Italia"),
                datosEntidadBuilder.Build(4498, "Bella Vista"),
                datosEntidadBuilder.Build(4499, "Belvedere"),
                datosEntidadBuilder.Build(4500, "Brazo Oriental"),
                datosEntidadBuilder.Build(4501, "Buceo"),
                datosEntidadBuilder.Build(4502, "Capurro"),
                datosEntidadBuilder.Build(4503, "Carrasco"),
                datosEntidadBuilder.Build(4504, "Carrasco Norte"),
                datosEntidadBuilder.Build(4505, "Casabó"),
                datosEntidadBuilder.Build(4506, "Casavalle"),
                datosEntidadBuilder.Build(4507, "Centro"),
                datosEntidadBuilder.Build(4508, "Cerrito de la Victoria"),
                datosEntidadBuilder.Build(4509, "Cerro Norte"),
                datosEntidadBuilder.Build(4510, "Ciudad Vieja"),
                datosEntidadBuilder.Build(4511, "Conciliación"),
                datosEntidadBuilder.Build(4512, "Cordón"),
                datosEntidadBuilder.Build(4513, "El Tobogán"),
                datosEntidadBuilder.Build(4514, "Flor de Maroñas"),
                datosEntidadBuilder.Build(4515, "Goes"),
                datosEntidadBuilder.Build(4516, "Ituzaingó"),
                datosEntidadBuilder.Build(4517, "Jacinto Vera"),
                datosEntidadBuilder.Build(4518, "Jardines del Hipódromo"),
                datosEntidadBuilder.Build(4519, "La Blanqueada"),
                datosEntidadBuilder.Build(4520, "La Chancha"),
                datosEntidadBuilder.Build(4521, "La Comercial"),
                datosEntidadBuilder.Build(4522, "La Cruz de Carrasco"),
                datosEntidadBuilder.Build(4523, "La Figurita"),
                datosEntidadBuilder.Build(4524, "La Mondiola"),
                datosEntidadBuilder.Build(4525, "La Unión"),
                datosEntidadBuilder.Build(4526, "Larrañaga"),
                datosEntidadBuilder.Build(4527, "Las Acacias"),
                datosEntidadBuilder.Build(4528, "Lavalleja"),
                datosEntidadBuilder.Build(4529, "Lezica"),
                datosEntidadBuilder.Build(4530, "Los Bulevares"),
                datosEntidadBuilder.Build(4531, "Malvín"),
                datosEntidadBuilder.Build(4532, "Malvín Norte"),
                datosEntidadBuilder.Build(4533, "Manga"),
                datosEntidadBuilder.Build(4534, "Marconi"),
                datosEntidadBuilder.Build(4535, "Maroñas"),
                datosEntidadBuilder.Build(4536, "Nueva España"),
                datosEntidadBuilder.Build(4537, "Nuevo París"),
                datosEntidadBuilder.Build(4538, "Pajas Blancas"),
                datosEntidadBuilder.Build(4539, "Palermo"),
                datosEntidadBuilder.Build(4540, "Parque Batlle"),
                datosEntidadBuilder.Build(4541, "Parque Guaraní"),
                datosEntidadBuilder.Build(4542, "Parque Rodó"),
                datosEntidadBuilder.Build(4543, "Paso de la Arena"),
                datosEntidadBuilder.Build(4544, "Paso de las Duranas"),
                datosEntidadBuilder.Build(4545, "Paso Molino"),
                datosEntidadBuilder.Build(4546, "Peñarol"),
                datosEntidadBuilder.Build(4547, "Pérez Castellanos"),
                datosEntidadBuilder.Build(4548, "Piedras Blancas"),
                datosEntidadBuilder.Build(4549, "Plácido Ellauri"),
                datosEntidadBuilder.Build(4550, "Pocitos"),
                datosEntidadBuilder.Build(4551, "Prado"),
                datosEntidadBuilder.Build(4552, "Punta Carretas"),
                datosEntidadBuilder.Build(4553, "Punta de Rieles"),
                datosEntidadBuilder.Build(4554, "Punta Gorda"),
                datosEntidadBuilder.Build(4555, "Reducto"),
                datosEntidadBuilder.Build(4556, "Santa Catalina"),
                datosEntidadBuilder.Build(4557, "Santiago Vázquez"),
                datosEntidadBuilder.Build(4558, "Sayago"),
                datosEntidadBuilder.Build(4559, "Simón Bolívar"),
                datosEntidadBuilder.Build(4560, "Tres Cruces"),
                datosEntidadBuilder.Build(4561, "Tres Ombúes"),
                datosEntidadBuilder.Build(4562, "Villa Colón"),
                datosEntidadBuilder.Build(4563, "Villa del Cerro"),
                datosEntidadBuilder.Build(4564, "Villa Dolores"),
                datosEntidadBuilder.Build(4565, "Villa Española"),
                datosEntidadBuilder.Build(4566, "Villa Muñoz")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(ProvinciaUruguay.Paysandú).Id,
            [
                datosEntidadBuilder.Build(4567, "Arbolito"),
                datosEntidadBuilder.Build(4568, "Beisso"),
                datosEntidadBuilder.Build(4569, "Casa Blanca"),
                datosEntidadBuilder.Build(4570, "Cerro Chato"),
                datosEntidadBuilder.Build(4571, "Chapicuy"),
                datosEntidadBuilder.Build(4572, "Constancia"),
                datosEntidadBuilder.Build(4573, "Esperanza"),
                datosEntidadBuilder.Build(4574, "Estación Porvenir"),
                datosEntidadBuilder.Build(4575, "Gallinal"),
                datosEntidadBuilder.Build(4576, "Guichón"),
                datosEntidadBuilder.Build(4577, "Lorenzo Geyres"),
                datosEntidadBuilder.Build(4578, "Merinos"),
                datosEntidadBuilder.Build(4579, "Morató"),
                datosEntidadBuilder.Build(4580, "Orgoroso"),
                datosEntidadBuilder.Build(4581, "Paysandú"),
                datosEntidadBuilder.Build(4582, "Piedras Coloradas"),
                datosEntidadBuilder.Build(4583, "Piñera"),
                datosEntidadBuilder.Build(4584, "Porvenir"),
                datosEntidadBuilder.Build(4585, "Quebracho"),
                datosEntidadBuilder.Build(4586, "San Félix")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(ProvinciaUruguay.RioNegro).Id,
            [
                datosEntidadBuilder.Build(4587, "Algorta"),
                datosEntidadBuilder.Build(4588, "Bellaco"),
                datosEntidadBuilder.Build(4589, "Fray Bentos"),
                datosEntidadBuilder.Build(4590, "Grecco"),
                datosEntidadBuilder.Build(4591, "Las Cañas"),
                datosEntidadBuilder.Build(4592, "Menafra"),
                datosEntidadBuilder.Build(4593, "Nuevo Berlín"),
                datosEntidadBuilder.Build(4594, "San Javier"),
                datosEntidadBuilder.Build(4595, "Sarandí de Navarro"),
                datosEntidadBuilder.Build(4596, "Young")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(ProvinciaUruguay.Rivera).Id,
            [
                datosEntidadBuilder.Build(4597, "Lapuente"),
                datosEntidadBuilder.Build(4598, "Minas de Corrales"),
                datosEntidadBuilder.Build(4599, "Moirones"),
                datosEntidadBuilder.Build(4600, "Paso Ataques"),
                datosEntidadBuilder.Build(4601, "Rivera"),
                datosEntidadBuilder.Build(4602, "Tranqueras"),
                datosEntidadBuilder.Build(4603, "Vichadero")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(ProvinciaUruguay.Rocha).Id,
            [
                datosEntidadBuilder.Build(4604, "Aguas Dulces"),
                datosEntidadBuilder.Build(4605, "Arachania"),
                datosEntidadBuilder.Build(4606, "Barra de Valizas"),
                datosEntidadBuilder.Build(4607, "Barra del Chuy"),
                datosEntidadBuilder.Build(4608, "Cabo Polonio"),
                datosEntidadBuilder.Build(4609, "Castillos"),
                datosEntidadBuilder.Build(4610, "Cebollatí"),
                datosEntidadBuilder.Build(4611, "Chuy"),
                datosEntidadBuilder.Build(4612, "Costa Azul"),
                datosEntidadBuilder.Build(4613, "Dieciocho de Julio"),
                datosEntidadBuilder.Build(4614, "La Aguada"),
                datosEntidadBuilder.Build(4615, "La Coronilla"),
                datosEntidadBuilder.Build(4616, "La Esmeralda"),
                datosEntidadBuilder.Build(4617, "La Paloma"),
                datosEntidadBuilder.Build(4618, "La Pedrera"),
                datosEntidadBuilder.Build(4619, "Lascano"),
                datosEntidadBuilder.Build(4620, "Punta del Diablo"),
                datosEntidadBuilder.Build(4621, "Rocha"),
                datosEntidadBuilder.Build(4622, "San Luis al Medio"),
                datosEntidadBuilder.Build(4623, "Velázquez")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(ProvinciaUruguay.Salto).Id,
            [
                datosEntidadBuilder.Build(4624, "Albisu"),
                datosEntidadBuilder.Build(4625, "Belén"),
                datosEntidadBuilder.Build(4626, "Biassini"),
                datosEntidadBuilder.Build(4627, "Colonia Itapebí"),
                datosEntidadBuilder.Build(4628, "Colonia Lavalleja"),
                datosEntidadBuilder.Build(4629, "Garibaldi"),
                datosEntidadBuilder.Build(4630, "Laureles"),
                datosEntidadBuilder.Build(4631, "Palomas"),
                datosEntidadBuilder.Build(4632, "Parada Herrería"),
                datosEntidadBuilder.Build(4633, "Pueblo Fernández"),
                datosEntidadBuilder.Build(4634, "Rincón de Valentín"),
                datosEntidadBuilder.Build(4635, "Salto"),
                datosEntidadBuilder.Build(4636, "San Antonio"),
                datosEntidadBuilder.Build(4637, "Sarandí del Arapey"),
                datosEntidadBuilder.Build(4638, "Saucedo"),
                datosEntidadBuilder.Build(4639, "Termas del Arapey"),
                datosEntidadBuilder.Build(4640, "Termas del Daymán"),
                datosEntidadBuilder.Build(4641, "Villa Constitución")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(ProvinciaUruguay.SanJose).Id,
            [
                datosEntidadBuilder.Build(4642, "Boca del Cufré"),
                datosEntidadBuilder.Build(4643, "Cañada Grande"),
                datosEntidadBuilder.Build(4644, "Capurro"),
                datosEntidadBuilder.Build(4645, "Carreta Quemada"),
                datosEntidadBuilder.Build(4646, "Ciudad del Plata"),
                datosEntidadBuilder.Build(4647, "Delta del Tigre"),
                datosEntidadBuilder.Build(4648, "Ecilda Paullier"),
                datosEntidadBuilder.Build(4649, "Ituzaingó"),
                datosEntidadBuilder.Build(4650, "Juan Soler"),
                datosEntidadBuilder.Build(4651, "Kiyú"),
                datosEntidadBuilder.Build(4652, "Libertad"),
                datosEntidadBuilder.Build(4653, "Mal Abrigo"),
                datosEntidadBuilder.Build(4654, "Puntas de Valdez"),
                datosEntidadBuilder.Build(4655, "Rafael Perazza"),
                datosEntidadBuilder.Build(4656, "Raigón"),
                datosEntidadBuilder.Build(4657, "Rodríguez"),
                datosEntidadBuilder.Build(4658, "San José de Mayo"),
                datosEntidadBuilder.Build(4659, "Villa María")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(ProvinciaUruguay.Soriano).Id,
            [
                datosEntidadBuilder.Build(4660, "Agraciada"),
                datosEntidadBuilder.Build(4661, "Cañada Nieto"),
                datosEntidadBuilder.Build(4662, "Cardona"),
                datosEntidadBuilder.Build(4663, "Cuchilla del Perdido"),
                datosEntidadBuilder.Build(4664, "Dolores"),
                datosEntidadBuilder.Build(4665, "Egaña"),
                datosEntidadBuilder.Build(4666, "José Enrique Rodó"),
                datosEntidadBuilder.Build(4667, "Mercedes"),
                datosEntidadBuilder.Build(4668, "Palmar"),
                datosEntidadBuilder.Build(4669, "Palmitas"),
                datosEntidadBuilder.Build(4670, "Palo Solo"),
                datosEntidadBuilder.Build(4671, "Risso"),
                datosEntidadBuilder.Build(4672, "Santa Catalina"),
                datosEntidadBuilder.Build(4673, "Villa Soriano")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(ProvinciaUruguay.Tacuarembó).Id,
            [
                datosEntidadBuilder.Build(4674, "Achar"),
                datosEntidadBuilder.Build(4675, "Cuchilla de Peralta"),
                datosEntidadBuilder.Build(4676, "Cuchilla del Ombú"),
                datosEntidadBuilder.Build(4677, "Curtina"),
                datosEntidadBuilder.Build(4678, "Las Toscas"),
                datosEntidadBuilder.Build(4679, "Laureles"),
                datosEntidadBuilder.Build(4680, "Paso Bonilla"),
                datosEntidadBuilder.Build(4681, "Paso de los Toros"),
                datosEntidadBuilder.Build(4682, "Paso del Cerro"),
                datosEntidadBuilder.Build(4683, "San Gregorio de Polanco"),
                datosEntidadBuilder.Build(4684, "Tacuarembó"),
                datosEntidadBuilder.Build(4685, "Tambores")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(ProvinciaUruguay.TreintaYTres).Id,
            [
                datosEntidadBuilder.Build(4686, "Arrozal Treinta y Tres"),
                datosEntidadBuilder.Build(4687, "Cerro Chato"),
                datosEntidadBuilder.Build(4688, "General Enrique Martínez"),
                datosEntidadBuilder.Build(4689, "Isla Patrulla"),
                datosEntidadBuilder.Build(4690, "María Albina"),
                datosEntidadBuilder.Build(4691, "Santa Clara de Olimar"),
                datosEntidadBuilder.Build(4692, "Treinta y Tres"),
                datosEntidadBuilder.Build(4693, "Valentines"),
                datosEntidadBuilder.Build(4694, "Vergara"),
                datosEntidadBuilder.Build(4695, "Villa Passano"),
                datosEntidadBuilder.Build(4696, "Villa Sara")
            ]);
        }
    }
}
