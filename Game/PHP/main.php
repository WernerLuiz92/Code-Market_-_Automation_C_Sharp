<?php

// Code Market: controle o robô com código!
// Cada linha é um comando para o robô
// “Executar” roda tudo de cima para baixo
// Comandos e exemplos: a referência do “?”

// até a bancada de tomates, e pegar um
$robot->move(Direction::UP);
$robot->move(Direction::LEFT);
$robot->pick(Product::TOMATO);
// voltar para trás do caixa
$robot->move(Direction::RIGHT);
$robot->move(Direction::DOWN);
// até a sacola, e colocar o tomate nela
$robot->move(Direction::RIGHT);
$robot->turn(Direction::DOWN);
$robot->putInBag(Product::TOMATO);
// atrás do caixa, virado para ele
$robot->move(Direction::LEFT);
$robot->turn(Direction::DOWN);
