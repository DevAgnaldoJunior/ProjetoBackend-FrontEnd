
const API = {
    clientes: "/api/Clientes",
    contas: "/api/Contas",
    operacoes: "/api/Operacoes",
    auth: "/api/Auth/gerar-token"
};

const pagina = document.body.dataset.page;

let tokenJwt = null;
let expiracaoToken = 0;

const moeda = valor =>
    Number(valor).toLocaleString("pt-BR", {
        style: "currency",
        currency: "BRL"
    });

const dataBR = valor =>
    valor ? new Date(valor).toLocaleDateString("pt-BR") : "-";

function mensagem(texto, sucesso = true) {
    const elemento = document.getElementById("mensagem");
    if (!elemento) return;

    elemento.textContent = texto;
    elemento.className = sucesso
        ? "alert alert-success"
        : "alert alert-danger";
}

function limparMensagem() {
    const elemento = document.getElementById("mensagem");

    if (elemento) {
        elemento.textContent = "";
        elemento.className = "";
    }
}

// AUTENTICAÇÃO JWT

async function obterToken() {
    if (tokenJwt && Date.now() < expiracaoToken) {
        return tokenJwt;
    }

    const resposta = await fetch(API.auth, {
        method: "POST"
    });

    if (!resposta.ok) {
        throw new Error("Não foi possível obter o token JWT.");
    }

    const dados = await resposta.json();

    tokenJwt = dados.token;
    expiracaoToken =
        new Date(dados.expiracao).getTime() - 60000;

    return tokenJwt;
}

// REQUISIÇÕES HTTP

async function requisicao(
    url,
    metodo = "GET",
    dados = null,
    tentarNovamente = true
) {
    const opcoes = {
        method: metodo,
        headers: {}
    };

    if (dados !== null) {
        opcoes.headers["Content-Type"] = "application/json";
        opcoes.body = JSON.stringify(dados);
    }

    const operacaoProtegida =
        ["POST", "PUT", "DELETE", "PATCH"].includes(
            metodo.toUpperCase()
        );

    if (operacaoProtegida) {
        const token = await obterToken();

        opcoes.headers.Authorization = `Bearer ${token}`;
    }

    const resposta = await fetch(url, opcoes);

    if (
        resposta.status === 401 &&
        operacaoProtegida &&
        tentarNovamente
    ) {
        tokenJwt = null;
        expiracaoToken = 0;

        return requisicao(url, metodo, dados, false);
    }

    if (!resposta.ok) {
        let erro = `Erro HTTP ${resposta.status}`;
        const texto = await resposta.text();

        if (texto) {
            try {
                const json = JSON.parse(texto);

                erro = typeof json === "string"
                    ? json
                    : json.errors
                        ? Object.values(json.errors).flat().join(" ")
                        : json.title || erro;
            } catch {
                erro = texto;
            }
        }

        throw new Error(erro);
    }

    if (resposta.status === 204) return null;

    return resposta.json();
}

// TABELAS E FORMULÁRIOS

function adicionarLinha(tabela, valores) {
    const linha = document.createElement("tr");

    valores.forEach(valor => {
        const coluna = document.createElement("td");
        coluna.textContent = valor;
        linha.appendChild(coluna);
    });

    tabela.appendChild(linha);
}

function mostrarVazio(tabela, colunas, texto) {
    tabela.replaceChildren();

    const linha = document.createElement("tr");
    const coluna = document.createElement("td");

    coluna.colSpan = colunas;
    coluna.className = "empty-state";
    coluna.textContent = texto;

    linha.appendChild(coluna);
    tabela.appendChild(linha);
}

function preencherSelect(select, itens, textoPadrao, formatar) {
    select.replaceChildren();

    const inicial = document.createElement("option");
    inicial.value = "";
    inicial.textContent = textoPadrao;
    select.appendChild(inicial);

    itens.forEach(item => {
        const opcao = document.createElement("option");
        opcao.value = item.idCliente ?? item.idConta;
        opcao.textContent = formatar(item);
        select.appendChild(opcao);
    });
}

function tipoConta(conta) {
    if (conta.taxaSaque !== undefined) return "Corrente";
    if (conta.taxaRendimento !== undefined) return "Poupança";
    if (conta.limiteEmprestimo !== undefined) return "Empresarial";
    return "Bancária";
}

// CLIENTES

async function listarClientes() {
    const tabela = document.getElementById("tabelaClientes");

    try {
        const clientes = await requisicao(API.clientes);

        document.getElementById("totalClientes").textContent =
            clientes.length;

        if (!clientes.length) {
            mostrarVazio(tabela, 4, "Nenhum cliente cadastrado.");
            return;
        }

        tabela.replaceChildren();

        clientes.forEach(cliente => {
            adicionarLinha(tabela, [
                `#${cliente.idCliente}`,
                cliente.nome,
                cliente.cpf,
                cliente.endereco
            ]);
        });
    } catch (erro) {
        mensagem(erro.message, false);
    }
}

function iniciarClientes() {
    const form = document.getElementById("formCliente");
    const cpf = document.getElementById("cpf");

    cpf.addEventListener("input", () => {
        cpf.value = cpf.value.replace(/\D/g, "").slice(0, 11);
    });

    form.addEventListener("submit", async evento => {
        evento.preventDefault();
        limparMensagem();

        const dados = {
            nome: document.getElementById("nome").value,
            cpf: cpf.value,
            endereco: document.getElementById("endereco").value,
            dataNascimento:
                document.getElementById("dataNascimento").value
        };

        try {
            await requisicao(API.clientes, "POST", dados);
            form.reset();
            mensagem("Cliente cadastrado com sucesso!");
            await listarClientes();
        } catch (erro) {
            mensagem(erro.message, false);
        }
    });

    listarClientes();
}

// CONTAS

async function carregarClientesSelect() {
    const clientes = await requisicao(API.clientes);

    preencherSelect(
        document.getElementById("idCliente"),
        clientes,
        "Selecione um cliente",
        cliente => `${cliente.nome} — ID ${cliente.idCliente}`
    );
}

async function listarContas() {
    const tabela = document.getElementById("tabelaContas");

    try {
        const contas = await requisicao(API.contas);

        document.getElementById("totalContas").textContent =
            contas.length;

        document.getElementById("saldoTotal").textContent =
            moeda(contas.reduce(
                (total, conta) => total + Number(conta.saldo), 0
            ));

        if (!contas.length) {
            mostrarVazio(tabela, 5, "Nenhuma conta cadastrada.");
            return;
        }

        tabela.replaceChildren();

        contas.forEach(conta => {
            adicionarLinha(tabela, [
                `#${conta.idConta}`,
                conta.titular?.nome || conta.idCliente,
                tipoConta(conta),
                moeda(conta.saldo),
                dataBR(conta.dataAbertura)
            ]);
        });
    } catch (erro) {
        mensagem(erro.message, false);
    }
}

function iniciarContas() {
    const form = document.getElementById("formConta");

    form.addEventListener("submit", async evento => {
        evento.preventDefault();
        limparMensagem();

        const dados = {
            idCliente: Number(
                document.getElementById("idCliente").value
            ),
            tipoConta: document.getElementById("tipoConta").value,
            saldoInicial: Number(
                document.getElementById("saldoInicial").value
            )
        };

        try {
            await requisicao(API.contas, "POST", dados);
            form.reset();
            mensagem("Conta cadastrada com sucesso!");
            await listarContas();
        } catch (erro) {
            mensagem(erro.message, false);
        }
    });

    carregarClientesSelect().catch(erro =>
        mensagem(erro.message, false)
    );

    listarContas();
}

// OPERAÇÕES

const contaSelecionada = () =>
    document.getElementById("idConta").value;

async function carregarContasOperacoes() {
    try {
        const contas = await requisicao(API.contas);
        const origem = document.getElementById("idConta");
        const destino = document.getElementById("contaDestino");

        for (const select of [origem, destino]) {
            preencherSelect(
                select,
                contas,
                "Selecione uma conta",
                conta =>
                    `Conta #${conta.idConta} — ${conta.titular?.nome || "Cliente"}`
            );
        }

        document.getElementById("totalContas").textContent =
            contas.length;
    } catch (erro) {
        mensagem(erro.message, false);
    }
}

async function atualizarSaldo() {
    const id = contaSelecionada();
    const elemento = document.getElementById("saldo");

    if (!id) {
        elemento.textContent = moeda(0);

        mostrarVazio(
            document.getElementById("tabelaExtrato"),
            5,
            "Selecione uma conta para visualizar o extrato."
        );

        document.getElementById("totalTransacoes").textContent = 0;
        return;
    }

    try {
        const dados = await requisicao(
            `${API.operacoes}/saldo/${id}`
        );

        elemento.textContent = moeda(dados.saldo);
        await carregarExtrato();
    } catch (erro) {
        mensagem(erro.message, false);
    }
}

async function carregarExtrato() {
    const id = contaSelecionada();
    if (!id) return;

    try {
        const transacoes = await requisicao(
            `${API.operacoes}/extrato/${id}`
        );

        const tabela = document.getElementById("tabelaExtrato");

        document.getElementById("totalTransacoes").textContent =
            transacoes.length;

        if (!transacoes.length) {
            mostrarVazio(
                tabela, 5, "Nenhuma transação encontrada."
            );
            return;
        }

        tabela.replaceChildren();

        transacoes.forEach(transacao => {
            adicionarLinha(tabela, [
                `#${transacao.idTransacao}`,
                transacao.tipoTransacao,
                moeda(transacao.valor),
                new Date(transacao.dataTransacao)
                    .toLocaleString("pt-BR"),
                transacao.descricao || "-"
            ]);
        });
    } catch (erro) {
        mensagem(erro.message, false);
    }
}

async function executarOperacao(form, endpoint, dados, sucesso) {
    try {
        await requisicao(
            `${API.operacoes}/${endpoint}`,
            "POST",
            dados
        );

        form.reset();
        mensagem(sucesso);
        await atualizarSaldo();
    } catch (erro) {
        mensagem(erro.message, false);
    }
}

function iniciarOperacoes() {
    const origem = document.getElementById("idConta");

    origem.addEventListener("change", () => {
        limparMensagem();
        atualizarSaldo();
    });

    document.getElementById("formDeposito")
        .addEventListener("submit", async evento => {
            evento.preventDefault();

            if (!contaSelecionada()) {
                mensagem("Selecione uma conta.", false);
                return;
            }

            await executarOperacao(
                evento.target,
                "depositar",
                {
                    idConta: Number(contaSelecionada()),
                    valor: Number(
                        document.getElementById("valorDeposito").value
                    )
                },
                "Depósito realizado com sucesso!"
            );
        });

    document.getElementById("formSaque")
        .addEventListener("submit", async evento => {
            evento.preventDefault();

            if (!contaSelecionada()) {
                mensagem("Selecione uma conta.", false);
                return;
            }

            await executarOperacao(
                evento.target,
                "sacar",
                {
                    idConta: Number(contaSelecionada()),
                    valor: Number(
                        document.getElementById("valorSaque").value
                    )
                },
                "Saque realizado com sucesso!"
            );
        });

    document.getElementById("formTransferencia")
        .addEventListener("submit", async evento => {
            evento.preventDefault();

            if (!contaSelecionada()) {
                mensagem("Selecione a conta de origem.", false);
                return;
            }

            const destino = document.getElementById("contaDestino");

            await executarOperacao(
                evento.target,
                "transferir",
                {
                    idContaOrigem: Number(contaSelecionada()),
                    idContaDestino: Number(destino.value),
                    valor: Number(
                        document.getElementById("valorTransferencia").value
                    )
                },
                "Transferência realizada com sucesso!"
            );
        });

    carregarContasOperacoes();
    atualizarSaldo();
}

// INICIALIZAÇÃO

if (pagina === "clientes") iniciarClientes();
if (pagina === "contas") iniciarContas();
if (pagina === "operacoes") iniciarOperacoes();
