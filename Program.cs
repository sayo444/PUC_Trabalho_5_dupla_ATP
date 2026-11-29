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

}