class Program
{
    static StreamReader arqEntrada = new StreamReader("clinica_in.txt");
    static StreamWriter arqSaida = new StreamWriter("clinica_out.txt");

    static int[] crmMedicos;
    static string[] nomeMedicos;
    static string[] especialidadeMedicos;
    
    static int[] cpfPacientes;
    static string[] nomePacientes;
    static int[] idadePacientes;

    static void Main()
    {
        LerCadastros();
        ProcessarConsultas();
        arqEntrada.Close();
        arqSaida.Close();
    }

    static void LerCadastros()
    {
        int i, qtdMedicos, qtdPacientes;

        qtdMedicos = int.Parse(arqEntrada.ReadLine());

        crmMedicos = new int[qtdMedicos];
        nomeMedicos = new string[qtdMedicos];
        especialidadeMedicos = new string[qtdMedicos];

        for (i = 0; i < qtdMedicos; i++)
        {
            crmMedicos[i] = int.Parse(arqEntrada.ReadLine());
            nomeMedicos[i] = arqEntrada.ReadLine();
            especialidadeMedicos[i] = arqEntrada.ReadLine();
        }

        qtdPacientes = int.Parse(arqEntrada.ReadLine());

        cpfPacientes = new int[qtdPacientes];
        nomePacientes = new string[qtdPacientes];
        idadePacientes = new int[qtdPacientes];

        for (i = 0; i < qtdPacientes; i++)
        {
            cpfPacientes[i] = int.Parse(arqEntrada.ReadLine());
            nomePacientes[i] = arqEntrada.ReadLine();
            idadePacientes[i] = int.Parse(arqEntrada.ReadLine());
        }
    }

    static int BuscaMedico(int[] Medicos, int CRM)
    {
        int i = 0, posicao = -1;

        while (i < Medicos.Length && posicao == -1)
        {
            if (Medicos[i] == CRM)
                posicao = i;

            i++;
        }

        return posicao;
    }

    static int BuscaPaciente(int[] Pacientes, int CPF)
    {
        int i = 0, posicao = -1;

        while (i < Pacientes.Length && posicao == -1)
        {
            if (Pacientes[i] == CPF)
                posicao = i;

            i++;
        }

        return posicao;
    }

    static string BuscaEspecialidade(int[] Medicos, string[] Especialidades, int CRM)
    {
        int posicao;
        string especialidade = "";

        posicao = BuscaMedico(Medicos, CRM);

        if (posicao != -1)
            especialidade = Especialidades[posicao];

        return especialidade;
    }

    static void EscreverSaida(string texto)
    {
        Console.WriteLine(texto);
        arqSaida.WriteLine(texto);
    }

    static void ProcessarConsultas()
    {
        int qtdConsultas = int.Parse(arqEntrada.ReadLine());
        int[,] consultas = new int[qtdConsultas, 2];

        for (int i = 0; i < qtdConsultas; i++)
        {
            consultas[i, 0] = int.Parse(arqEntrada.ReadLine());
            consultas[i, 1] = int.Parse(arqEntrada.ReadLine());
        }

        ExibeResultados(crmMedicos, especialidadeMedicos, idadePacientes, consultas);
    }

    static void ExibeResultados( int[] Medicos, string[] Especialidades,int[] Idades,int[,] Consultas)
    {
        int qtdPediatria = 0;
        int qtdNaoNeurologia = 0;
        int qtdUrologia = 0;
        int somaIdadesUrologia = 0;

        for (int i = 0; i < Consultas.GetLength(0); i++)
        {
            int crm = Consultas[i, 0];
            int cpf = Consultas[i, 1];
            string especialidade = BuscaEspecialidade(Medicos, Especialidades, crm);

            if (especialidade == "Pediatria")
                qtdPediatria++;

            if (especialidade != "Neurologia")
                qtdNaoNeurologia++;

            if (especialidade == "Urologia")
            {
                int posicaoPaciente = BuscaPaciente(cpfPacientes, cpf);

                if (posicaoPaciente != -1)
                {
                    somaIdadesUrologia += Idades[posicaoPaciente];
                    qtdUrologia++;
                }
            }
        }

        double mediaIdadesUrologia = 0;

        if (qtdUrologia > 0)
            mediaIdadesUrologia = (double)somaIdadesUrologia / qtdUrologia;

        EscreverSaida($"Quantidade de consultas de pediatras: {qtdPediatria}");
        EscreverSaida($"Quantidade de consultas de médicos não neurologistas: {qtdNaoNeurologia}");
        EscreverSaida($"Soma das idades dos pacientes atendidos por urologistas: {somaIdadesUrologia}");
        EscreverSaida($"Média das idades dos pacientes atendidos por urologistas: {mediaIdadesUrologia.ToString("F2")}");
    }
}