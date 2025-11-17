# Gerenciamento de Pagamentos

## 🛠️ Pré-requisitos

Para rodar a aplicação localmente, você precisará:

* **PostgreSQL** instalado
* Usuário configurado: `postgres`
* Senha padrão: `12345`
* Banco de dados criado: `pagamentos_db`

> Caso utilize outro usuário, senha ou nome de banco, atualize as configurações no arquivo **appsettings.json** e na classe **PagamentosDbContextFactory**.

---

## 🚀 Como rodar o projeto

### 1. Clone ou baixe o repositório

```bash
git clone https://github.com/SEU_REPOSITORIO_AQUI.git](https://github.com/danieldias-s/gestao-pagamento.git
```

### 2. Compile o projeto

Abra no Visual Studio ou via terminal:

```bash
dotnet build
```

### 3. Execute o projeto

Ao rodar pela primeira vez, as **migrations serão aplicadas automaticamente**, criando as tabelas do banco.

```bash
dotnet run
```

---

## ▶️ Fluxo de Uso da Aplicação

### 1. **Cadastrar um Centro de Custo**

Antes de criar qualquer plano ou cobrança, cadastre pelo menos um centro de custo.

### 2. **Criar um Responsável**

No módulo de "Responsáveis", cadastre a pessoa responsável pelos pagamentos.

### 3. **Criar um Plano para o Usuário**

* Selecione o responsável
* Escolha um centro de custo
* Informe:

  * Valor total
  * Quantidade de parcelas
  * Data inicial do plano
* Se houver mais de uma parcela, as datas seguintes serão geradas automaticamente mês a mês.
* Escolha o método de pagamento:

  * **Boleto**
  * **Pix**
* Salve o plano

### 4. **Visualizar Planos e Cobranças**

No menu de "Responsáveis":

* Clique em **Ver Planos** para listar os planos do usuário
* Clique em **Ver Cobranças** para visualizar todas as cobranças geradas

### 5. **Registrar Pagamento**

Para cobrança elegível para pagamento:

* Status deve estar como **Emitida**
* Não pode estar **Vencida**
* Não pode estar **Cancelada**

Clique em **Registrar Pagamento** para concluir o pagamento.

### 6. **Buscar e Gerenciar Cobranças**

No menu de "Cobranças":

* Filtre por responsável ou outros critérios
* É possível:

  * Registrar pagamento (se permitido)
  * Cancelar cobrança (se estiver no status **Emitida**)

---

## 🧩 Observações

* O sistema gerencia automaticamente as datas das parcelas
* Métodos de pagamento atualmente suportados: **Boleto** e **Pix**
* Apenas cobranças com status **Emitida** podem ser pagas ou canceladas

---

## 📌 Licença

Este projeto é de uso pessoal/estudo. Ajuste conforme necessidade.

---

Se quiser, posso adicionar prints, diagramas, endpoints ou instruções avançadas no README.
