using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VerstaApp.Infrastructure.Migrations
{
    public partial class SeedDevOrders : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
INSERT INTO orders (id, sender_city, sender_address, receiver_city, receiver_address, weight_kg, pickup_date, created_at_utc) VALUES
  (gen_random_uuid(), 'Москва',          'ул. Тверская, 12',   'Санкт-Петербург', 'Невский пр., 88',                0.50, CURRENT_DATE + interval '1 days',  now() - interval '14 days'),
  (gen_random_uuid(), 'Казань',          'ул. Баумана, 7',     'Москва',          'ул. Арбат, 5',                   3.25, CURRENT_DATE + interval '2 days',  now() - interval '13 days'),
  (gen_random_uuid(), 'Новосибирск',     'Красный пр., 28',    'Екатеринбург',    'ул. Ленина, 14',                 7.80, CURRENT_DATE + interval '3 days',  now() - interval '12 days'),
  (gen_random_uuid(), 'Краснодар',       'ул. Красная, 31',    'Сочи',            'Курортный пр., 50',             12.50, CURRENT_DATE + interval '4 days',  now() - interval '11 days'),
  (gen_random_uuid(), 'Санкт-Петербург', 'Невский пр., 1',     'Москва',          'Тверская, 9',                   18.00, CURRENT_DATE + interval '5 days',  now() - interval '10 days'),
  (gen_random_uuid(), 'Москва',          'Кутузовский пр., 4', 'Казань',          'ул. Пушкина, 3',                22.30, CURRENT_DATE + interval '6 days',  now() - interval '9 days'),
  (gen_random_uuid(), 'Екатеринбург',    'пр. Ленина, 50',     'Челябинск',       'ул. Кирова, 100',               35.00, CURRENT_DATE + interval '8 days',  now() - interval '8 days'),
  (gen_random_uuid(), 'Владивосток',     'Океанский пр., 17',  'Хабаровск',       'ул. Карла Маркса, 9',           50.00, CURRENT_DATE + interval '10 days', now() - interval '7 days'),
  (gen_random_uuid(), 'Москва',          'Ленинский пр., 70',  'Нижний Новгород', 'ул. Большая Покровская, 25',     4.40, CURRENT_DATE + interval '11 days', now() - interval '6 days'),
  (gen_random_uuid(), 'Санкт-Петербург', 'Литейный пр., 22',   'Псков',           'Октябрьский пр., 8',             9.90, CURRENT_DATE + interval '13 days', now() - interval '5 days'),
  (gen_random_uuid(), 'Казань',          'Кремлёвская, 1',     'Уфа',             'ул. Пушкина, 11',               15.50, CURRENT_DATE + interval '15 days', now() - interval '4 days'),
  (gen_random_uuid(), 'Новосибирск',     'ул. Кирова, 27',     'Томск',           'пр. Ленина, 36',                27.75, CURRENT_DATE + interval '16 days', now() - interval '3 days'),
  (gen_random_uuid(), 'Сочи',            'Курортный пр., 75',  'Краснодар',       'ул. Красная, 32',               44.20, CURRENT_DATE + interval '18 days', now() - interval '2 days'),
  (gen_random_uuid(), 'Москва',          'ул. Арбат, 17',      'Санкт-Петербург', 'Невский пр., 100',             100.00, CURRENT_DATE + interval '22 days', now() - interval '1 day'),
  (gen_random_uuid(), 'Калининград',     'Ленинский пр., 5',   'Москва',          'Кутузовский пр., 1',           250.00, CURRENT_DATE + interval '25 days', now());
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
